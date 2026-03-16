using System.Collections;
using System.Collections.Generic;
using System.Numerics;
using UnityEngine;

public class AreaIsSecureChecker : MonoBehaviour
{
    public float Radius;
    public Transform CentreOfArea;
    public bool IsAreaSecure;
    public bool ObjectiveCompleted;
    [SerializeField] private LevelController lvlCntrllr;
    [SerializeField] private bool ShutOffWhenAreaSecure;
    [SerializeField] private bool RequiresCompletedObjective;
    [SerializeField] private string MethodToInvokeWhenSecure;
    [Tooltip("This is needed so we know how much memory to allocate for the physics proximity check.")]
    [SerializeField] private int MaximumAnticipatedHostiles;

    private Collider[] contacts;

    private void OnTriggerEnter(Collider other) {
        if (!RequiresCompletedObjective || ObjectiveCompleted) {
            if (other.gameObject.name.ToLower() == "sarge") {
                enabled = true;
                GetComponent<Collider>().enabled = false;
            }
        }
    }

    private void Start() {
        contacts = new Collider[MaximumAnticipatedHostiles];
    }

    private void Update() {
        IsAreaSecure = !HostilesNearby();
        if (IsAreaSecure) {
            lvlCntrllr.Invoke(MethodToInvokeWhenSecure, 0f);
        }
        if (IsAreaSecure && ShutOffWhenAreaSecure)
            enabled = false;
    }

    private bool HostilesNearby() {
        int overlapSphereResult = Physics.OverlapSphereNonAlloc(CentreOfArea.position, Radius, contacts, (1 << 7));
        if (overlapSphereResult > 0) {
            foreach (Collider c in contacts) {
                if (c != null && c.CompareTag("Hostile"))
                    return true;
            }
        }
        return false;
    }
}
