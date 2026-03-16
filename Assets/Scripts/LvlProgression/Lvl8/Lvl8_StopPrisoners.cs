using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class Lvl8_StopPrisoners : MonoBehaviour
{
    [SerializeField] private Lvl8Ctl lvl8Ctl;

    private void OnTriggerEnter(Collider other) {
        Debug.Log($"Lvl8_StopPrisoner Diags: trigger entered by {other.gameObject.name}");
        if (other.gameObject.layer == 7) {
            // important that the first pris reaches his stop before the spider does.

            lvl8Ctl.DoomedPrisNMA = other.gameObject.GetComponent<NavMeshAgent>();
            lvl8Ctl.Start_OrStop_Prisoners(isStarting: false);
        }
    }
}
