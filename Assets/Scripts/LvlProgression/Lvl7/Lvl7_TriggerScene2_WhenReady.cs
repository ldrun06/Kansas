using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Lvl7_TriggerScene2_WhenReady : MonoBehaviour
{
    [SerializeField] private Lvl7Ctl lvl7Ctl;
    [SerializeField] private Transform sargeTrnsfrm;
    [SerializeField] private Health Rflmn1;
    [SerializeField] private Health Rflmn2;
    [SerializeField] private Health MGnnr1;
    [SerializeField] private Health MGnnr2;
    [SerializeField] private Health Tank;

    [Tooltip("This is public so I can monitor it in the inspector during tests.")]
    public bool CheckingTheAreaIsSecure;

    private Func<Health, Health, Health, Health, Health, bool> enemiesNoLongerThreat = (rflmn1, rflmn2, mgnnr1, mgnnr2, tank) => {
        return
        (rflmn1 == null || rflmn1.CurrHealth <= 0) &&
        (rflmn2 == null || rflmn2.CurrHealth <= 0) &&
        (mgnnr1 == null || mgnnr1.CurrHealth <= 0) &&
        (mgnnr2 == null || mgnnr2.CurrHealth <= 0) &&
        (tank == null || tank.CurrHealth <= 0);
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
            //Debug.Log("Lvl Rescue Diags: Checking that Sarge is within range, and also that the five nearby enemies are neutralized.");
            if (SargeWithinRange()){
                //Debug.Log("Lvl Rescue Diags: Found that Sarge is within range.");
                if (enemiesNoLongerThreat(Rflmn1, Rflmn2, MGnnr1, MGnnr2, Tank)) {
                    lvl7Ctl.Set_ObjectiveCompleted_ForWayBack();
                    lvl7Ctl.Start_Cutscene(sceneID: 2);
                    //Debug.Log("Lvl Rescue Diags: Found that the five nearby enemies are neutralized.");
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
