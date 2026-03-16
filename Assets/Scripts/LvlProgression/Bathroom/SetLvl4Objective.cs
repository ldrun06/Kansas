using StarterAssets;
using UnityEngine;

public class SetLvl4Objective : MonoBehaviour
{
    [SerializeField] private Lvl4Ctl lvl4Ctl;
    [SerializeField] private FollowSarge spyFollowsSarge;
    [SerializeField] private GlobalControl globalControl;
    [SerializeField] private Transform SecondObjectiveLocation;
    [SerializeField] private MiniMapMember spyMiniMapMember;
    [SerializeField] private float SpysInitialHealth;

    private void OnTriggerEnter(Collider other) {
        if (string.Compare(other.gameObject.name, "Sarge", System.StringComparison.OrdinalIgnoreCase) == 0) {
            lvl4Ctl.Set_ObjectiveCompleted_ForTriggerAreas(isCompleted: true);
            GetComponent<Collider>().enabled = false;

            spyFollowsSarge.enabled = true;
            spyFollowsSarge.StartOrStop_FollowingSarge(startingToFollow: true);
            spyMiniMapMember.SetUp_MiniMapImg();

            spyFollowsSarge.gameObject.TryGetComponent_LogErrorOtherwise<Health>(out Health h, $"{spyFollowsSarge.gameObject.name}: I need a Health component!");
            h.CurrHealth = SpysInitialHealth;

            //Sarge will still be moving, potentially into the water, if we don't neutralize his inputs.
            other.gameObject.GetComponent<ThirdPersonController>().ResetAllMovement();// we don't need TryGetComponent<T>() because Sarge needed such a controller to get here in the first place.

            globalControl.Set_CurrObjective_Name($"Find and capture the <color={globalControl.spyHtml}>Spy</color>", $"Escort the <color={globalControl.spyHtml}>Spy</color> back to the Plastic World.");
            globalControl.Set_CurrObjective_Location(SecondObjectiveLocation.position);
            globalControl.Toggle_ObjectiveUpdateMenu(true);
        }
    }
}
