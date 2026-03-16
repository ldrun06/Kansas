using System;
using System.Collections;
using System.Collections.Generic;
using UnityEditor.PackageManager.UI;
using UnityEngine;

public class PortalEnemySpawner : MustClearEnemiesFirst {
    private Collider coll;
    private Coroutine spawner;

    [Tooltip("This must match the number of destination and spawn transforms.")]
    [SerializeField] private List<GameObject> templates;
    [Tooltip("This must match the number of destination transforms and spawn templates.")]
    [SerializeField] private List<Transform> spawnPosRots;
    [Tooltip("This must match the number of template and spawn transforms.")]
    [SerializeField] private List<Transform> destPosRots;
    [SerializeField] private GameObject blueSparkles;
    [Tooltip("Distance above the running soldier's spawn spot. Makes sure the blue sparkles spawn at the right location when he emerges from the portal.")]
    [SerializeField] private float sparkles_VerticalOffset;

    private void Start() {
        Initialize();
        if (templates.Count != destPosRots.Count)
            Debug.LogError($"{gameObject.name}: I need to have the same number of templates as I have destinations for my spawns.");
        gameObject.TryGetComponent_LogErrorOtherwise<Collider>(out coll, $"{gameObject.name}: I need a collider component!");
    }

    private void OnTriggerEnter(Collider other) {
        if (string.Compare(other.gameObject.name, "Sarge", System.StringComparison.OrdinalIgnoreCase) == 0) {
            spawner = StartCoroutine(SpawnOneAtATime());
            coll.enabled = false;
        }
    }

    private IEnumerator SpawnOneAtATime() {
        int cntr = -1;
        Transform spawnPosRot;
        ParticleSystem blueSparkles_PS;
        AudioSource sparkleSFX;
        GameObject parent = new GameObject("portalEnemySpawnerPrnt");
        foreach (GameObject t in templates) {
            cntr++;
            spawnPosRot = spawnPosRots[cntr];

            // this is an issue, since it's instantiating the object twice.
            var sparkles = Instantiate(blueSparkles, spawnPosRot.position + Vector3.up * sparkles_VerticalOffset, spawnPosRot.rotation);
            sparkles.TryGetComponent_LogErrorOtherwise<ParticleSystem>(out blueSparkles_PS, $"{sparkles.name}: I need a Particle System component!");
            sparkles.TryGetComponent_LogErrorOtherwise<AudioSource>(out sparkleSFX, $"{sparkles.name}: I need an Audio Source component!");
            sparkles.TryGetComponent_LogErrorOtherwise<Lifetime>(out Lifetime sparkleLifetime, $"{sparkles.name}: I need a Lifetime component!");

            blueSparkles_PS.Play();
            sparkleSFX.Play();
            sparkleLifetime.enabled = true;

            var npc = Instantiate(t, spawnPosRot.position, spawnPosRot.rotation);
            npc.transform.parent = parent.transform;
            var rtt = npc.AddComponent<RunToTarget>();
            npc.TryGetComponent_LogErrorOtherwise<Patrol>(out Patrol p, $"{gameObject.name}: spawn template ${npc.name} needs a Patrol script :(");
            p.IsStationary = false;
            p.IsPatrol = false;
            p.Waypoints.Add(destPosRots[cntr]);
            npc.TryGetComponent_LogErrorOtherwise<FieldOfView>(out FieldOfView fov, $"{gameObject.name}: an NPC being spawned needs a FieldOfView component.");
            fov.StartOrStop_FOVCoroutine(false);

            if (npc.TryGetComponent<Health>(out Health h))
                EnemiesWhoMustBeEliminatedFirst.Add(h);

            yield return new WaitForSeconds(1f);
        }
    }
}
