using UnityEngine;

public class Lvl4EndMissionAreaTrigger : MonoBehaviour {
    [SerializeField] private Lvl4Ctl lvl4Ctl;
    [SerializeField] private GlobalControl globalControl;

    private void OnTriggerEnter(Collider other) {
        if (string.Compare(other.gameObject.name, "Sarge", System.StringComparison.OrdinalIgnoreCase) == 0) {
            if (lvl4Ctl.SpyCaptured) {
                globalControl.EndMission(didSargeSucceed: true, lvlPlayed: 4);
            }
        }
    }
}
