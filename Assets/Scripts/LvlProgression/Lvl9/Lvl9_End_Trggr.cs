using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Lvl9_End_Trggr : MonoBehaviour
{
    [SerializeField] private GlobalControl _gc;
    private void OnTriggerEnter(Collider other) {
        if (string.Compare(other.gameObject.name, "Sarge", System.StringComparison.OrdinalIgnoreCase) == 0) {
            _gc.EndMission(didSargeSucceed: true);
        }
    }
}
