using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

[System.Serializable]
public class Spawn {
    public GameObject Template;
    public Transform SpawnTrnsfrm;
}

/// <summary>
/// If IsPatrolling is true, then it is expected that the patrol waypoints be children objects of the transform for the spawn location.
/// </summary>
public class SpawnAfterDelay : MonoBehaviour
{
    [SerializeField] private int spawnDelay;
    [SerializeField] private List<Spawn> spawns;
    [Tooltip("Whether or not to add a Patrol script and assign waypoints when the character is spawned. Requires that the waypoints be " +
        "childer of the spawn Transform.")]
    [SerializeField] private bool IsPatrolling;
    [SerializeField] private float timeBetweenSpawns;
    [SerializeField] private AudioClip footstepClip;
    void Start()
    {
        StartCoroutine(Wait_Then_Spawn());
    }

    private IEnumerator Wait_Then_Spawn() {
        //TODO- should probably only delay if there are no death records.
        yield return new WaitForSeconds(spawnDelay);
        foreach (Spawn s in spawns) {
            var npc = GameObject.Instantiate(s.Template, s.SpawnTrnsfrm.position, s.SpawnTrnsfrm.rotation);

            if (IsPatrolling) {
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
}
