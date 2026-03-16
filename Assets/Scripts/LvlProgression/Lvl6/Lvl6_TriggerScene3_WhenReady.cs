using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Lvl6_TriggerScene3_WhenReady : MonoBehaviour
{
    [SerializeField] private Lvl6Ctl lvl6Ctl;
    [SerializeField] private Transform sargeTrnsfrm;
    [SerializeField] private Health Rflmn1;
    [SerializeField] private Health Rflmn2;
    [SerializeField] private Health Rflmn3;
    [SerializeField] private Health Rflmn4;
    [SerializeField] private Health MGnnr;

    // this is public so I can monitor it in the Inspector during tests.
    public bool CheckingTheAreaIsSecure;

    private Func<Health, Health, Health, Health, Health, bool> enemiesNoLongerThreat = (rflmn1, rflmn2, rflmn3, rflmn4, mgnnr) => {
        return
        (rflmn1 == null || rflmn1.CurrHealth <= 0) &&
        (rflmn2 == null || rflmn2.CurrHealth <= 0) &&
        (rflmn3 == null || rflmn3.CurrHealth <= 0) && 
        (rflmn4 == null || rflmn4.CurrHealth <= 0) && 
        (mgnnr == null || mgnnr.CurrHealth <= 0);
    };
    [Tooltip("For some reason, the sphere's radius is .5 but Sarge is 6.3 units away when he enters the sphere. So I have the actual distance saved here in the Inspector.")]
    public float sargeRescueRadius;
    private SphereCollider coll;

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
            //Debug.Log("Lvl Rescue Diags: Checking that Sarge is within range, and also that the four nearby enemies are neutralized.");
            if (SargeWithinRange()){
                //Debug.Log("Lvl Rescue Diags: Found that Sarge is within range.");
                if (enemiesNoLongerThreat(Rflmn1, Rflmn2, Rflmn3, Rflmn4, MGnnr)) {
                    lvl6Ctl.Start_Cutscene(sceneID: 3);
                    //Debug.Log("Lvl Rescue Diags: Found that the four nearby enemies are neutralized.");
                    enabled = false;
                }
            }
        }
    }
    private bool SargeWithinRange() {
        //Debug.Log($"Here's the distance: {Vector3.Distance(sargeTrnsfrm.position, transform.position)}");
        return Vector3.Distance(sargeTrnsfrm.position, transform.position) <= sargeRescueRadius;
    }
}
