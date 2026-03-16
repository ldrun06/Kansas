using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TriggerFunctionInLevelController : MonoBehaviour
{
    [SerializeField] private LevelController lvlCtl;
    [SerializeField] private string functionToCall;
    private void OnTriggerEnter(Collider other) {
        if (string.Compare(other.gameObject.name, "sarge", System.StringComparison.OrdinalIgnoreCase) == 0) {
            lvlCtl.Invoke(functionToCall, 1f);
            GetComponent<Collider>().enabled = false;
        }
    }
}
