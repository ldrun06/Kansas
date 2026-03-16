using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Lvl7_EndTrggr : MonoBehaviour
{
    [SerializeField] private Lvl7Ctl lvl7Ctl;
    [SerializeField] private GlobalControl _gc;
    private void OnTriggerEnter(Collider other) {
        if (string.Compare(other.gameObject.name, "Sarge", System.StringComparison.OrdinalIgnoreCase) == 0) {
            if (lvl7Ctl.IsThickRescued) {
                lvl7Ctl.Start_Cutscene(sceneID: 3);
            }
        }
    }
}
