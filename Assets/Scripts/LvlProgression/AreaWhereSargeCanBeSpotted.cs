using System;
using System.Collections;
using System.Collections.Generic;
using UnityEditor.PackageManager.UI;
using UnityEngine;
using UnityEngine.UIElements;

public class AreaWhereSargeCanBeSpotted : SoldierSpawner
{
    [SerializeField] private AudioSource alarmSFX;
    [SerializeField] private List<AIHealth> spotters;
    [SerializeField] private GameObject huey;
    [SerializeField] private Transform hueySpawnSpot;
    [SerializeField] private float hueySpeed;
    [SerializeField] private List<Transform> hueyPatrolPoints;
    [Tooltip("Assumes that there're the same number of spawns, spawn spots and dest spots.")]
    [SerializeField] private List<GameObject> soldierSpawns;
    [Tooltip("Assumes that there're the same number of spawns, spawn spots and dest spots.")]
    [SerializeField] private List<Transform> soldierSpawnSpots;
    [Tooltip("Assumes that there're the same number of spawns, spawn spots and dest spots.")]
    [SerializeField] private List<Transform> soldierDestSpots;
    [SerializeField] private string spottedMessage;
    [SerializeField] private float spottedMessageTime;
    [SerializeField] private GlobalControl gc;

    private Func<List<AIHealth>, bool> spottersStillSpotting = (list) => {
        foreach (AIHealth h in list) {
            if (h != null && h.CurrHealth > 0) return true;
        }
        return false;
    };

    private void OnTriggerEnter(Collider other) {
        if (other.gameObject.name.ToLower() == "sarge") {
            if (spottersStillSpotting(spotters)) {
                if (!string.IsNullOrEmpty(spottedMessage)) Show_Spotted_Warning();
                StartCoroutine(PlayAlarmSFX_ForThreeRounds());
                Spawn_IfReady(other);// inherited method that calls Spawn_WithDelays() and disables the collider
                this.enabled = false;
            }
        }
    }

    private IEnumerator PlayAlarmSFX_ForThreeRounds() {
        float len = alarmSFX.clip.length;
        alarmSFX.Play();// assumed to configured with the 'loop' setting.
        yield return new WaitForSeconds(3 * len);
        alarmSFX.Stop();
    }

    private void Show_Spotted_Warning() {
        gc.Run_FlashDialogue_Sequence(spottedMessage, spottedMessageTime, FactionHelper.Global_EnemyFactionSelection);
    }

    public override IEnumerator Spawn_WithDelays() {
        if (huey != null) {
            var spawn = Instantiate(huey, hueySpawnSpot.position, hueySpawnSpot.rotation);
            spawn.TryGetComponent_LogErrorOtherwise<HueyPatrol>(out HueyPatrol hp, $"{huey.name}: I need a HueyPatrol component!");
            hp.desiredSpeed = hueySpeed;
            foreach (var point in hueyPatrolPoints) {
                hp.Waypoints.Add(point);
            }
        }
        yield return null;
        int itr = -1;
        Transform startPos, destPos;
        foreach (var soldier in soldierSpawns) {
            itr++;
            startPos = soldierSpawnSpots[itr];
            destPos = soldierDestSpots[itr];
            var npc = Instantiate(soldier, startPos.position, startPos.rotation);

            npc.AddComponent<RunToTarget>();

            npc.TryGetComponent_LogErrorOtherwise<Patrol>(out Patrol pat, $"{npc.name}: I need a Patrol component!");
            pat.IsStationary = false;
            pat.IsPatrol = false;
            pat.Waypoints.Add(destPos);

            npc.TryGetComponent_LogErrorOtherwise<FieldOfView>(out FieldOfView fov, $"{gameObject.name}: " +
                $"an NPC being spawned needs a FieldOfView component.");
            fov.StartOrStop_FOVCoroutine(false);
            
        }
    }
}
