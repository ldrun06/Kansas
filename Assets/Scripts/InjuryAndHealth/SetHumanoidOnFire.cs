using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// This class is only meant to be active while a character is on fire;
/// </summary>
public class SetHumanoidOnFire : MonoBehaviour
{
    [SerializeField] private GameObject chestBone;
    [SerializeField] private GameObject hipBone;
    [SerializeField] private GameObject LeftFemurBone;
    [SerializeField] private GameObject RightFemurBone;
    [SerializeField] private GameObject LeftHumerusBone;
    [SerializeField] private GameObject RightHumerusBone;
    [SerializeField] private GameObject Fire_PS;
    [Tooltip("Size for fires on the victim's limbs. Meant to be smaller than Torso Scale.")]
    [SerializeField] private float limbScale;
    [Tooltip("Size for fires on the victim's torso. Meant to be larger than Limb Scale.")]
    [SerializeField] private float torsoScale; // 

    /// <summary>
    /// Depending on odd-or-evenness of the framecount, sets certain bones of a humanoid
    /// character on fire by spawning a particle system as a child of that bone.
    /// </summary>
    public void SetBody_OnFire() {
        List<GameObject> flammableObjects = new List<GameObject>() {
            chestBone,
            hipBone,
            LeftFemurBone,
            LeftHumerusBone,
            RightHumerusBone,
            RightFemurBone // ordered so that both sides of the body are 
            // set on fire, regardless of whether we're doing odds or evens.
        };
        int initialIndex = Time.frameCount % 2;
        for (int i = initialIndex; i < flammableObjects.Count; i += 2) {
            SetBone_OnFire(flammableObjects[i],
                ( i == 1 || i == 0 ) ? torsoScale : limbScale);
        }
    }

    private void SetBone_OnFire(GameObject bone, float scale) {
        var flame = Instantiate(Fire_PS);
        flame.SetActive(true);
        flame.transform.SetParent(bone.transform, worldPositionStays: false);
        flame.transform.localPosition = Vector3.zero;
        flame.transform.localScale = Vector3.one * scale;
    }
}
