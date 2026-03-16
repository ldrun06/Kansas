using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Lvl8_DespawnPrisonersBeforeSpiderOMatic : MonoBehaviour
{
    [SerializeField] private Lvl8Ctl lvl8Ctl;
    private void OnTriggerEnter(Collider other) {
        if (string.Compare(other.gameObject.name, "Sarge", System.StringComparison.OrdinalIgnoreCase) == 0) {
            lvl8Ctl.DespawnPrisonersBeforeSpiderOMatic();
            GetComponent<Collider>().enabled = false;
        }
    }
}
