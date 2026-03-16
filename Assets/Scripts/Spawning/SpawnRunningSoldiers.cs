using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class SpawnRunningSoldiers : SoldierSpawner
{
    public GameObject exampleEnemy;
    public List<Transform> startingPosEnemies;
    [SerializeField] private bool enemyTracksSarge;
    public float stoppingDistance;
    public List<Transform> destinationPosEnemies;
    public GameObject exampleFriendly;
    public List<Transform> startingPosFriendlies;
    public List<Transform> destinationPosFriendlies;
    public List<GameObject> otherTriggerAreas;

    private void Start() {

    }

    private void OnTriggerEnter(Collider other) {
        if (other.gameObject.CompareTag("Player") && ReadyToDespawn()) {
            if (startingPosEnemies.Count == destinationPosEnemies.Count && startingPosEnemies.Count != 0 && destinationPosEnemies.Count != 0)
                SpawnNPCs_AndAssignGoals(isEnemy: true);
            if (startingPosFriendlies.Count == destinationPosFriendlies.Count && startingPosFriendlies.Count != 0 && destinationPosFriendlies.Count != 0)
                SpawnNPCs_AndAssignGoals(isEnemy: false);
            foreach (GameObject triggerArea in otherTriggerAreas) {
                if (triggerArea.TryGetComponent<Collider>(out Collider col)) {
                    col.enabled = false;
                }
            }
            Destroy(gameObject);
        }
    }

    private bool ReadyToDespawn() {
        return !requiresCompletedObjective || objectiveCompleted;
    }

    private void SpawnNPCs_AndAssignGoals(bool isEnemy) { // this is for one-time spawns that run in one direction, then stop somewhere.
        GameObject example = isEnemy ? exampleEnemy : exampleFriendly;
        if (example == null)// either no friendlies or no enemies in this spawn.
            return;
        List<Transform> startingSpots = isEnemy ? startingPosEnemies : startingPosFriendlies;
        List<Transform> destinations = isEnemy ? destinationPosEnemies : destinationPosFriendlies;
        int index = -1;
        foreach (var startPos in startingSpots) { // I want it organized under a parent Transform, so these coords need to be converted to World Space.
            index++;
            var npc = Instantiate(example, startPos.position, startPos.rotation);
            var rtt = npc.AddComponent<RunToTarget>();
            if (enemyTracksSarge)
                rtt.stoppingDistance = stoppingDistance;
            rtt.enemyTracksSarge = enemyTracksSarge;
            if (npc.TryGetComponent<Patrol>(out Patrol p)) {
                p.IsStationary = false;
                p.IsPatrol = false;
                p.Waypoints.Add(destinations[index]);
                if (!npc.TryGetComponent<FieldOfView>(out FieldOfView fov))
                    Debug.LogError($"{gameObject.name}: an NPC being spawned needs a FieldOfView component.");
                fov.StartOrStop_FOVCoroutine(false);
            }
        }
    }

    public override IEnumerator Spawn_WithDelays() {
        yield return null;
    }
}
