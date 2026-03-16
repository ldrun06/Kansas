using UnityEngine;

public class Lvl10_WaitForPortalAreaClear : MonoBehaviour
{
    [SerializeField] private Health Rflmn1;
    [SerializeField] private Health Rflmn2;
    [SerializeField] private Health Shtgnmn;
    [SerializeField] private Health RflmnKneeling;

    [SerializeField] private bool CheckingAreaIsSecure;

    [SerializeField] private Collider EndLvlTrggr;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (CheckingAreaIsSecure) {
            if (CoastIsClear()) {
                EndLvlTrggr.enabled = true;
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
        if ((Rflmn1 != null && Rflmn1.CurrHealth > 0) ||
        (Rflmn2 != null && Rflmn2.CurrHealth > 0) ||
        (Shtgnmn != null && Shtgnmn.CurrHealth > 0) ||
        (RflmnKneeling != null && RflmnKneeling.CurrHealth > 0))
            return false;
        return true;
    }
}
