using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

/// <summary>
/// This class should be retired in favour of SpawnAfterDelay.
/// </summary>
[System.Serializable]
public class SpawnPatrollingSoldiersFromTrigger : SoldierSpawner {
    [SerializeField] private float timeBetweenSpawns;
    [SerializeField] private List<Spawn> spawns;
    [SerializeField] private AudioClip footstepClip;

    private void OnTriggerEnter(Collider other) {
        Spawn_IfReady(other);
    }

    /// <summary>
    /// ASSUMES that the object has childe objects that correspond to their patrol path.
    /// </summary>
    /// <returns></returns>
    public override IEnumerator Spawn_WithDelays() {
        foreach (Spawn s in spawns) {
            var npc = GameObject.Instantiate(s.Template, s.SpawnTrnsfrm.position, s.SpawnTrnsfrm.rotation);
            npc.TryGetComponent_LogErrorOtherwise<NavMeshAgent>(out NavMeshAgent nma, $"{npc.name}: I need a NavMeshAgent!");
            nma.enabled = true;
            npc.TryGetComponent_LogErrorOtherwise<Patrol>(out Patrol patrolScript, $"{npc.name}: I need a Patrol script!");
            patrolScript.IsPatrol = true;
            patrolScript.IsStationary = false;
            patrolScript.LandingAudioClip = footstepClip;
            patrolScript.Waypoints.Clear();// To prevent nullrefs, the example objects have dummy waypoints assigned to them.
            foreach (Transform waypoint in s.SpawnTrnsfrm) {
                patrolScript.Waypoints.Add(waypoint);
            }
            yield return new WaitForSeconds(timeBetweenSpawns);
        }
    }
}
