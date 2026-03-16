using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// The 'up' direction on the minimap needs to be the global X. The "horizontal" direction on the minimap needs to be global Z.
/// </summary>
[Tooltip("When you make Sarge's Heroes 2, change this whole script so that the width of the map follows the global x-axis, rather than the global z. Consequently," +
    " the height of the map would represent the global z-axis. This is so that the camera can be conveniently oriented for the minimap shot just by clicking the y-axis " +
    "in Unity's orientation widget. The lower left world point would be at a lower x-coordinate and a lower z-coordinate.")]
public class MiniMapMember : MonoBehaviour {
    [Tooltip("Whether or not the object should be map-visible at the moment.")]
    public bool IsOnMap;
    [Tooltip("Cuts the object off from the map when set to false. Prevents accidental placement of characters back on the minimap after they're dead.")]
    public bool CanStillBeOnMap;
    [Tooltip("Needs to be further along on the global Z-axis than the upper right point. Lower on the x-axis.")]
    public Transform LowerLeft_WorldPt;
    [Tooltip("Needs to be lower on the global Z-axis than the lower left point. Higher on the x-axis.")]
    public Transform UpperRight_WorldPt;

    [SerializeField] private Sprite NonColouredMapSprite;
    [SerializeField] private MiniMap miniMap;
    private Image miniMapImg;
    private Coroutine mapUpdateRoutine;
    private float worldLvlWidth, worldLvlHeight, mapWidth, mapHeight;
    private Faction faction;
    [SerializeField] private float updateDelay;
    [Tooltip("No matter how hard I tried to fix it, icons on the map were always slightly offset from where they should be. These adjustments are a kind of band-aid solution.")]
    [SerializeField] private float horizonalMapAdjustment, verticalMapAdjustment;
    [Tooltip("For the player. Determines the distance at which NPCs become visible.")]
    [SerializeField] private float detectRadius;
    [SerializeField] private bool isFlashing;
    [SerializeField] private bool hasOwnColour;
    [SerializeField] private Color overrideColour;
    private string imgName;

    // Start is called before the first frame update
    void Awake()
    {
        CanStillBeOnMap = true;
        if (!TryGetComponent<Faction>(out faction) && !hasOwnColour)
            Debug.LogError($"{gameObject.name}: I could not get my faction component for some reason.");
        worldLvlWidth = Mathf.Abs(LowerLeft_WorldPt.position.z - UpperRight_WorldPt.position.z);
        worldLvlHeight = Mathf.Abs(LowerLeft_WorldPt.position.x - UpperRight_WorldPt.position.x);
    }

    /// <summary>
    /// Updates the MiniMap with a new sprite for this character/marker.
    /// </summary>
    public void SetUp_MiniMapImg() {
        //Debug.Log($"{gameObject.name}: Setting up the mini map img.");
        IsOnMap = true;
        Color desiredColour = hasOwnColour ? overrideColour : GlobalControl.MaterialList[faction.FactionAssignment].color; // only the white objective marker should be flashing.
        Texture2D copyTexture = new Texture2D(NonColouredMapSprite.texture.width, NonColouredMapSprite.texture.height, NonColouredMapSprite.texture.format, false);
        Graphics.CopyTexture(NonColouredMapSprite.texture, 0, 0, copyTexture, 0, 0);
        var rect = NonColouredMapSprite.rect;
        var pivot = NonColouredMapSprite.pivot;
        var colourData = copyTexture.GetPixels();
        for (int i = 0; i < colourData.Length; i++) {
            if (colourData[i].a > 0x0) { // only adjust the pixels that are not transparent
                colourData[i].r = desiredColour.r;
                colourData[i].g = desiredColour.g;
                colourData[i].b = desiredColour.b;
            }
        }
        copyTexture.SetPixels(colourData);
        copyTexture.Apply();
        var mem = miniMap.AddNewMember();
        miniMapImg = mem.Item1;
        imgName = mem.Item2;

        miniMapImg.rectTransform.anchorMin = Vector2.zero;
        miniMapImg.rectTransform.anchorMax = Vector2.zero;
        miniMapImg.rectTransform.anchoredPosition = Vector2.zero;

        miniMapImg.sprite = Sprite.Create(copyTexture, rect, pivot);

        if (miniMap.gameObject.TryGetComponent<Image>(out Image img)) {
            mapWidth = img.rectTransform.rect.width;
            mapHeight = img.rectTransform.rect.height;
        }
        else
            Debug.LogError($"{gameObject.name}: my mini-map image was not able to use the minimap's Image component.");
        if (isFlashing)
            StartCoroutine(Flashing_Routine(desiredColour));
        mapUpdateRoutine = StartCoroutine(Map_Update_Routine());
    }

    public void Remove_Member_FromMiniMap() {
        miniMap.RemoveMember(imgName);
    }

    private IEnumerator Map_Update_Routine() {
        Collider[] otherMiniMapImgs;
        while (IsOnMap) {
            if (miniMapImg != null) {
                var x = LowerLeft_WorldPt.position.z - transform.position.z;
                var y = UpperRight_WorldPt.position.x - transform.position.x;
                float xProportion_inLvl = x / worldLvlWidth;
                float yProportion_inLvl = y / worldLvlHeight;

                Vector2 posOnMap = new Vector2(mapWidth * xProportion_inLvl + horizonalMapAdjustment, mapHeight * (1 - yProportion_inLvl) + verticalMapAdjustment);
                miniMapImg.rectTransform.anchoredPosition = posOnMap;
            }
            var fullMask = (1 << LayerMask.NameToLayer("Player")) | (1 << LayerMask.NameToLayer("People")) | (1 << LayerMask.NameToLayer("Vehicles"));
            if (CompareTag("Player") && (otherMiniMapImgs = Physics.OverlapSphere(transform.position, detectRadius, fullMask)).Length != 0) {
                foreach (Collider c in otherMiniMapImgs) {
                    if (c.TryGetComponent<MiniMapMember>(out MiniMapMember mmm) && mmm.CanStillBeOnMap && !mmm.IsOnMap) {
                        mmm.SetUp_MiniMapImg();
                    }
                }
            }
            yield return new WaitForSeconds(updateDelay);
        }
        miniMap.RemoveMember(imgName);
    }

    private IEnumerator Flashing_Routine(Color flashingColour) {
        float r = flashingColour.r, g = flashingColour.g, b = flashingColour.b, alpha = 0.02f, diff = .02f; 
        // I know, magic number, but I'm just trying to create a flashing 'X' here...
        while (IsOnMap) {
            if (alpha <= 0f || alpha >= 1f)
                diff *= -1;
            alpha += diff;
            miniMapImg.color = new Color(r, g, b, alpha);
            yield return null;
        }
    }
}
