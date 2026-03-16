using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BadHueySpawner : SoldierSpawner {
    [SerializeField] private float timeBetweenSpawns;
    [SerializeField] private List<Spawn> spawns;
    [SerializeField] private bool spawnsAtStart;

    public override IEnumerator Spawn_WithDelays() {
        foreach (Spawn s in spawns) {
            var npc = GameObject.Instantiate(s.Template, s.SpawnTrnsfrm.position, s.SpawnTrnsfrm.rotation);
            npc.TryGetComponent_LogErrorOtherwise<HueyPatrol>(out HueyPatrol cont, $"{s.Template.name}: I need an NPC_HueyController component!");
            cont.Start_ChopperSFX();
            npc.name = $"BadHuey {Guid.NewGuid().ToString()}";
            foreach (Transform childe in s.SpawnTrnsfrm) {
                cont.Waypoints.Add( childe );
            }
            yield return new WaitForSeconds(timeBetweenSpawns);
        }
        yield return null;
    }

    private void Start() {
        if (spawnsAtStart) {
            StartCoroutine(Spawn_WithDelays());
        }
    }

    private void OnTriggerEnter(Collider other) {
        if (!spawnsAtStart) {
            Spawn_IfReady(other);
        }
    }
}