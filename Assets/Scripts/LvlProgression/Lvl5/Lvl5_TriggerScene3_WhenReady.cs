using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Lvl5_TriggerScene3_WhenReady : MonoBehaviour
{
    [SerializeField] private Lvl5Ctl lvl5Ctl;
    [SerializeField] private Transform sargeTrnsfrm;
    [SerializeField] private Health SniperInTower;
    [SerializeField] private Health SniperInTower2;
    [SerializeField] private Health Shtgnmn;
    [SerializeField] private Health MGnnr1;
    [SerializeField] private Health MGnnr2;

    // this is public so I can monitor it in the Inspector during tests.
    public bool CheckingTheAreaIsSecure;

    [Tooltip("For some reason, the sphere's radius is .5 but Sarge is 6.3 units away when he enters the sphere. So I have the actual distance saved here in the Inspector.")]
    public float sargeRescueRadius;
    private SphereCollider coll;

    private bool EnemiesNoLongerThreat() {
        if ( (SniperInTower != null && SniperInTower.CurrHealth > 0) ||
        (SniperInTower2 != null && SniperInTower2.CurrHealth > 0) ||
        (Shtgnmn != null && Shtgnmn.CurrHealth > 0) ||
        (MGnnr1 != null && MGnnr1.CurrHealth > 0) ||
        (MGnnr2 != null && MGnnr2.CurrHealth > 0) )
            return false;
        return true;

    }

    private void OnTriggerEnter(Collider other) {
        if (string.Compare(other.gameObject.name, "Sarge", System.StringComparison.OrdinalIgnoreCase) == 0) { // ASSUMES that I have no other GameObject named "Sarge"
            CheckingTheAreaIsSecure = true;
            coll.enabled = false;
        }
    }

    // Start is called before the first frame update
    void Start()
    {
        gameObject.TryGetComponent_LogErrorOtherwise<SphereCollider>(out coll, $"{gameObject.name}: I need a SphereCollider so I can reference the radius, so I can check if Sarge has rescued Riff.");
    }

    // Update is called once per frame
    void Update() {
        if (CheckingTheAreaIsSecure) {
            //Debug.Log("Checking that Sarge is within range, and also that the four nearby enemies are neutralized.");
            if (SargeWithinRange()){
                //Debug.Log("Found that Sarge is within range.");
                if (EnemiesNoLongerThreat()) {
                    lvl5Ctl.Start_Cutscene(sceneID: 3);
                    lvl5Ctl.IsTimerRunning = false;
                    lvl5Ctl.RiffsFuseLit = false;
                    lvl5Ctl.Reset_Timer();
                    //Debug.Log("Found that the four nearby enemies are neutralized.");
                    enabled = false;
                }
            }
        }
    }
    private bool SargeWithinRange() {
        Debug.Log($"Here's the distance: {Vector3.Distance(sargeTrnsfrm.position, transform.position)}");
        return Vector3.Distance(sargeTrnsfrm.position, transform.position) <= sargeRescueRadius;
    }
}
