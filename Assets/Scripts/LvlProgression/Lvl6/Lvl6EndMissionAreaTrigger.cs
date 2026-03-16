using UnityEngine;

public class Lvl6EndMissionAreaTrigger : MonoBehaviour {
    [Tooltip("Should be used to check that the portal squad is eliminated, before Sarge can be allowed through.")]
    [SerializeField] private Lvl6Ctl lvl6Ctl;
    [SerializeField] private GlobalControl globalControl;
    [SerializeField] private MustClearEnemiesFirst mustClearEnemiesFirst;
    private bool areWeChecking;

    private void OnTriggerEnter(Collider other) {
        if (string.Compare(other.gameObject.name, "Sarge", System.StringComparison.OrdinalIgnoreCase) == 0) {
            areWeChecking = true;
        }
    }
    private void Update() {
        if (areWeChecking) {
            if (mustClearEnemiesFirst.EnemiesAreCleared()) {
                // The squad at the end could theoretically follow Sarge through the portal.
                // So it makes sense to check that they are gone before allowing Sarge to finish the mission.
                globalControl.EndMission(didSargeSucceed: true, lvlPlayed: 6);
            }
        }
    }
}
