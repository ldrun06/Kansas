using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Lvl10_WaitForDoghouseClear : MonoBehaviour
{
    [SerializeField] private Health RflmnProne;
    [SerializeField] private Health FlmtrprKneeling;

    [SerializeField] private bool CheckingAreaIsSecure;

    [SerializeField] private Collider RescueScorchTrggr;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update() {
        if (CheckingAreaIsSecure) {
            if (CoastIsClear()) {
                RescueScorchTrggr.enabled = true;
                enabled = false;
            }
        }
    }

    private void OnTriggerEnter(Collider other) {
        if (string.Compare(other.gameObject.name, "Sarge", System.StringComparison.OrdinalIgnoreCase) == 0) { // ASSUMES that I have no other GameObject named "Sarge"
            CheckingAreaIsSecure = true;
            GetComponent<Collider>().enabled = false;
        }
    }

    private bool CoastIsClear() {
        if ((RflmnProne != null && RflmnProne.CurrHealth > 0) ||
        (FlmtrprKneeling != null && FlmtrprKneeling.CurrHealth > 0))
            return false;
        return true;
    }
}
