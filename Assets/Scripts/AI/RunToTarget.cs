using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

/// <summary>
/// Disables the NPC's FOV and sets the "StillRunning" bool in the animator to true until the NPC has reached his target.
/// Then this script should disable itself.
/// </summary>
public class RunToTarget : MonoBehaviour {
    public bool enemyTracksSarge;
    public GameObject sarge;
    public float stoppingDistance;

    private Vector3 lastKnownSargePos;
    private FieldOfView fov;
    private Animator anim;
    private int animIDRunning;
    private int animIDEngaged;

    private bool scanning;

    private NavMeshAgent agent;
    private Patrol patrol;
    private AimForwardWhileRunning afwr;
    void Start()
    {
        if (!TryGetComponent<FieldOfView>(out fov))
            Debug.LogError($"{gameObject.name}: this game object should have a FieldOfView script!");
        fov.enabled = false;
        if (!TryGetComponent<Animator>(out anim))
            Debug.LogError($"{gameObject.name}: this game object should have Animator Controller!");
        if (!TryGetComponent<NavMeshAgent>(out agent))
            Debug.LogError($"{gameObject.name}: this game object should have a NavMeshAgent!");
        if (!TryGetComponent<Patrol>(out patrol))
            Debug.LogError($"{gameObject.name}: this game object should have a Patrol script!");
        if (enemyTracksSarge) {
            sarge = GameObject.Find("Sarge");
            lastKnownSargePos = sarge.transform.position;
            Track_TowardSarge();
        }
        else
            stoppingDistance = .05f;
        animIDRunning = Animator.StringToHash("StillRunning");
        animIDEngaged = Animator.StringToHash("Engaged");
        anim.SetBool(animIDRunning, true);
        //no biggie if the NPC doesn't have an AimForwardWhileRunning script.
        if (TryGetComponent<AimForwardWhileRunning>(out afwr)){
        }
        //withinRange = () => agent.remainingDistance < stoppingDistance;
        //withinRange = () => Vector3.Distance(sarge.transform.position, lastKnownSargePos) > stoppingDistance;
        //withinRange = () => Vector3.Distance(sarge.transform.position, transform.position) > stoppingDistance;

        StartCoroutine(RTT_WaitForNotPending());
    }

    private bool SargeWithinRange() {
        return Vector3.Distance(sarge.transform.position, transform.position) < stoppingDistance;
    }

    private void Track_TowardSarge() {
        patrol.Waypoints.Clear();
        patrol.Waypoints.Add(sarge.transform);

        lastKnownSargePos = sarge.transform.position;
        if (agent != null && agent.isActiveAndEnabled) agent.destination = lastKnownSargePos;
    }

    private void StartOrStopPassiveScan(bool isStarting) {
        //Debug.Log($"RTT Diags: {gameObject.name}: I'm {(isStarting ? "starting" : "ending")} my FOV routine.");
        fov.enabled = isStarting;
        fov.StartOrStop_FOVCoroutine(isStarting);
        if (afwr != null)
            afwr.enabled = !isStarting;
    }

    private void RTT_FrameByFrame() {
        if (patrol.Waypoints.Count != 1) {
            Debug.LogError($"RTT Diags: {gameObject.name} should have only one waypoint in its Patrol script!");
        }
        else if (enemyTracksSarge) {
            if (!SargeWithinRange()) {
                anim.SetBool(animIDEngaged, false);
                //Debug.Log($"RTT Diags: {gameObject.name}: Sarge is not within range.");
                Track_TowardSarge();
                if (scanning == true) {
                    //Debug.Log($"RTT Diags: {gameObject.name}: stopping my scan.");
                    scanning = false;
                    StartOrStopPassiveScan(false);
                    anim.SetBool(animIDRunning, true);
                    agent.isStopped = false;
                }
            }
            else {
                //Debug.Log($"RTT Diags: {gameObject.name}: Sarge is within range.");
                if (scanning == false) {
                    //Debug.Log($"RTT Diags: {gameObject.name}: starting my scan.");
                    scanning = true;
                    StartOrStopPassiveScan(true);
                    anim.SetBool(animIDRunning, false);
                    agent.isStopped = true;
                }
            }
        }
        else {// just running to one point.
            if (agent.remainingDistance < 0.05f) {//
                // The Hoover level has a strange bug where if an NPC is spawned a couple of seconds after the scene loads, then its
                // NavMeshAgent will not correctly save its remaining distance property. It's because the agent's
                // path is still pending, causing the remaining distance to be incorrectly reported to be zero.
                //Debug.Log($"{gameObject.name}: my NavMeshAgent is being disabled. Remaining distance: {agent.remainingDistance}");
                if (afwr != null)
                    afwr.enabled = false;
                agent.isStopped = true;
                agent.enabled = false;
                enabled = false;
                anim.SetBool(animIDRunning, false);
                fov.enabled = true;
                fov.StartOrStop_FOVCoroutine(isStarting: true);
                StopAllCoroutines();
            }
        }
    }

    /// <summary>
    /// Meant to be stopped by a call to StopAllCoroutines().
    /// </summary>
    /// <returns></returns>
    private IEnumerator RTT_WaitForNotPending() {
        while (true) {
            if (agent != null && agent.isActiveAndEnabled) {
                //Debug.Log($"{gameObject.name}: RTT Diags: my NavMeshAgent's remaining distance: {agent.remainingDistance}");
                if (!agent.pathPending) {
                    RTT_FrameByFrame();
                    yield return null;
                }
                else {
                    //Debug.Log($"{gameObject.name}: path is pending, waiting to start an iteration of the RunToTarget algorithm.");
                    yield return null;
                }
            }
        }
    }
}