using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

[System.Serializable]

public class SpawnStationarySoldiersFromTrigger : SoldierSpawner {
    [SerializeField] private float timeBetweenSpawns;
    [SerializeField] private List<Spawn> spawns;
    [SerializeField] private AudioClip footstepClip;


    private void OnTriggerEnter(Collider other) {
        Spawn_IfReady(other);
    }

    public override IEnumerator Spawn_WithDelays() {
        foreach (Spawn s in spawns) {
            var npc = GameObject.Instantiate(s.Template, s.SpawnTrnsfrm.position, s.SpawnTrnsfrm.rotation);
            npc.TryGetComponent_LogErrorOtherwise<NavMeshAgent>(out NavMeshAgent nma, $"{npc.name}: I need a NavMeshAgent!");
            nma.enabled = false;
            npc.TryGetComponent_LogErrorOtherwise<Patrol>(out Patrol patrolScript, $"{npc.name}: I need a Patrol script!");
            patrolScript.IsPatrol = false;
            patrolScript.IsStationary = true;
            patrolScript.LandingAudioClip = footstepClip;
            yield return new WaitForSeconds(timeBetweenSpawns);
        }
    }
}
