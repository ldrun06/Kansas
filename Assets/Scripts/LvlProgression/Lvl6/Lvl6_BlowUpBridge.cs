using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Lvl6_BlowUpBridge : MonoBehaviour
{
    [SerializeField] private Lvl6Ctl lvl6Ctl;
    private void OnTriggerEnter(Collider other) {
        if (other.gameObject.name.ToLower() == "sarge") {
            lvl6Ctl.Start_Cutscene(2);
            GetComponent<Collider>().enabled = false;
        }
    }
}
