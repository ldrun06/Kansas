using StarterAssets;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SlowDownSarge : MonoBehaviour
{
    [SerializeField] private float factoryByWhichSargeIsSlowed;
    private void OnTriggerEnter(Collider other) {
        if (string.Compare(other.gameObject.name, "Sarge", System.StringComparison.OrdinalIgnoreCase) == 0) {
            other.gameObject.TryGetComponent_LogErrorOtherwise<ThirdPersonController>(out ThirdPersonController tpc, $"{other.gameObject.name}: I need a ThirdPersonController component!");
            tpc.Adjust_SargesMoveSpeed(1f / factoryByWhichSargeIsSlowed, isBeingSlowed: true);
        }
    }

    /// <summary>
    /// Unfortunately, OnTriggerExit is not completely reliable. If Sarge catches a ledge, it's possible for him to climb out of the mud such that the OnTriggerExit() is never called.
    /// So be careful that there's nothing for Sarge to automatically climb out of out of the mud.
    /// </summary>
    /// <param name="other"></param>
    private void OnTriggerExit(Collider other) {
        if (string.Compare(other.gameObject.name, "Sarge", System.StringComparison.OrdinalIgnoreCase) == 0) {
            other.gameObject.TryGetComponent_LogErrorOtherwise<ThirdPersonController>(out ThirdPersonController tpc, $"{other.gameObject.name}: I need a ThirdPersonController component!");
            tpc.Adjust_SargesMoveSpeed(factoryByWhichSargeIsSlowed, isBeingSlowed: false);
        }
    }
}
