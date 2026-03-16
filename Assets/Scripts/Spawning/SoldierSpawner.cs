using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class SoldierSpawner : MonoBehaviour {
    [SerializeField] protected bool requiresCompletedObjective;
    [SerializeField] protected bool objectiveCompleted;

    protected void Spawn_IfReady(Collider other) {
        if (!requiresCompletedObjective || objectiveCompleted) {
            if (string.Compare(other.gameObject.name, "Sarge", System.StringComparison.OrdinalIgnoreCase) == 0) {
                StartCoroutine(Spawn_WithDelays());
                GetComponent<Collider>().enabled = false;
            }
        }
    }

    public abstract IEnumerator Spawn_WithDelays();

    public bool ObjectiveCompleted { get => requiresCompletedObjective & objectiveCompleted; set => objectiveCompleted = value; }
}
