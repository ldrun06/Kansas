using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ZapperTrigger : MonoBehaviour
{
    private void OnTriggerEnter(Collider other) {
        Debug.Log("ZapperTrigger Diags: collision registered.");
        if (other.gameObject.name.ToLower() == "sarge") {
            if (other.gameObject.TryGetComponent<PlayerHealth>(out PlayerHealth ph)) {
                ph.IsBeingElectrocuted = true;
                ph.AdjustHealth(-int.MaxValue);
            }
        }
    }
}
