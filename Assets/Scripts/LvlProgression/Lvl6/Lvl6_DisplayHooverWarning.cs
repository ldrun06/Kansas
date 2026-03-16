using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Lvl6_DisplayHooverWarning : MonoBehaviour
{
    [SerializeField] private Lvl6Ctl lvl6Ctl;

    private Collider coll;

    void Start() {
        gameObject.TryGetComponent_LogErrorOtherwise<Collider>(out coll, $"{gameObject.name}: I need a collider so I can check if Sarge has entered this area.");
    }

    private void OnTriggerEnter(Collider other) {
        if (string.Compare(other.gameObject.name, "Sarge", System.StringComparison.OrdinalIgnoreCase) == 0) { // ASSUMES that I have no other GameObject named "Sarge"
            lvl6Ctl.RunHooverWarning();
            coll.enabled = false;
        }
    }
}
