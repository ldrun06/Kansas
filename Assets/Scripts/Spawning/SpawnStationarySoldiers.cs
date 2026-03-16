using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]

public class SpawnStationarySoldiers : SoldierSpawner {
    [SerializeField] private float timeBetweenSpawns;
    [SerializeField] private List<Spawn> spawns;

    private void OnTriggerEnter(Collider other) {
        if (!requiresCompletedObjective || ObjectiveCompleted) {
            if (string.Compare(other.gameObject.name, "Sarge", System.StringComparison.OrdinalIgnoreCase) == 0) {
                StartCoroutine(Spawn_WithDelays());
                GetComponent<Collider>().enabled = false;
            }
        }
    }

    public override IEnumerator Spawn_WithDelays() {
        foreach (Spawn s in spawns) {
            GameObject.Instantiate(s.Template, s.SpawnTrnsfrm.position, s.SpawnTrnsfrm.rotation);
            yield return new WaitForSeconds(timeBetweenSpawns);
        }
    }
}
