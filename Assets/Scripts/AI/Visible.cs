using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Visible : MonoBehaviour
{
    [SerializeField] private float visiblePointBoxColliderScale;
    [SerializeField] private Faction faction;
    [SerializeField] private Health health;

    [Tooltip("To make the game more challenging, arrange this list so the first visible point is in the center of the character.")]
    public List<Transform> VisiblePoints;

    private void Start() {
        gameObject.TryGetComponent_LogErrorOtherwise<Faction>(out Faction f, $"{gameObject.name}: I need a faction component so my Visible script can expose my faction assignment!");
        int faction = f.FactionAssignment;
        foreach (Transform t in VisiblePoints) {
            t.gameObject.AddComponent<BoxCollider>().size = Vector3.one * visiblePointBoxColliderScale;
            var vp = t.gameObject.AddComponent<VisiblePoint>();
            vp.FactionAssignment = faction;
            vp.CharactersHealthScript = health;
        }
    }

    public int GetFaction() {
        return faction.FactionAssignment;
    }

    public void SetCharacterVisible(bool isSettingVisible) {
        Collider c;
        foreach (Transform t in VisiblePoints) {
            if (t.gameObject.TryGetComponent<Collider>(out c)) {
                Debug.Log($"Visible Diags: setting a point to {(isSettingVisible ? "visible" : "not visible")}");
                c.enabled = isSettingVisible;
            }
        }
    }
}
