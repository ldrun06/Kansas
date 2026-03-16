using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TriggerScene2 : MonoBehaviour
{
    [SerializeField] private Lvl5Ctl lvl5Ctl;
    private void OnTriggerEnter(Collider other) {
        if (other.gameObject.name == "Sarge") {
            lvl5Ctl.Start_Cutscene(2);
            GetComponent<Collider>().enabled = false;
        }
    }
}
