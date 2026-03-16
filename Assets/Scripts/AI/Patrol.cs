using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class Patrol : Patroller
{
    Animator anim;
    NavMeshAgent agent;
    public bool IsStationary;
    public bool IsPatrol;
    public float remainingDistance;
    public float SpeedChangeRate;
    [Range(0, 1)] public float rotationDamping;

    private int animSpeedId;
    private float targetSpeed;
    private float _speed;
    private float currentSpeedThisFrame;

    [Header("Audio Stuff")]
    public AudioClip LandingAudioClip;
    public AudioClip[] FootstepAudioClips;
    [Range(0, 1)] public float FootstepAudioVolume = 0.3f;

    [SerializeField] private float normalSpeed;

    void Start() {
        Init_Fields();
        animSpeedId = Animator.StringToHash("Speed");
        TryGetComponent<Animator>(out anim);
        currWaypointIndex = 0;
        agent = GetComponent<NavMeshAgent>();
        currentSpeedThisFrame = agent.speed;
        targetSpeed = agent.speed;
        _speed = agent.speed;
        if (!IsStationary) {
            agent.enabled = true;
            agent.SetDestination(Waypoints[0].position);
            if (IsPatrol)// sometimes a spawn has just one destination.
                nav = StartCoroutine(WaypointCoroutine());
        }
    }

    // Update is called once per frame
    void Update()
    {
        //Debug.Log($"{gameObject.name}: my NavMeshAgent is{(agent.enabled ? "" : " not")} activated.");
        currentSpeedThisFrame = agent.velocity.magnitude;
        _speed = Mathf.Lerp(currentSpeedThisFrame, targetSpeed, Time.deltaTime * SpeedChangeRate);
        if (anim != null) // The tank object does not need an anim component.
            anim.SetFloat(animSpeedId, _speed);
        //Debug.Log($"fov.CanSeeEnemy: {fov.CanSeeEnemy}\nfov.SightedEnemyRef: {fov.SightedTarget}");
        FightingCheck_UpdateFrame();
    }

    protected override void WaypointNav() {
        targetSpeed = agent.speed;
        if (agent.enabled) {
            remainingDistance = agent.remainingDistance;
            if (agent.remainingDistance < .05f) {
                // he's reached his destination, now on to next destination
                if (Waypoints.Count > 0) {
                    currWaypointIndex = (currWaypointIndex + 1) % Waypoints.Count;
                    agent.SetDestination(Waypoints[currWaypointIndex].position);
                }
            }
        }
    }

    protected override void Stop_Or_Continue(bool settingToGo = true) {
        if ( (settingToGo && nav != null) || (!settingToGo && nav == null) )
             return;
        if (TryGetComponent<NavMeshAgent>(out NavMeshAgent nma) && nma.enabled) {
            nma.isStopped = !settingToGo;
            //Debug.Log($"{gameObject.name}: attempting to stop...");
            if (!settingToGo) {
                StopCoroutine(nav);
                nav = null;
            }
            else {
                nav = StartCoroutine(WaypointCoroutine());
            }
        }
    }

    private void OnFootstep(AnimationEvent animationEvent) {
        if (animationEvent.animatorClipInfo.weight > 0.5f) {
            if (FootstepAudioClips.Length > 0) {
                var index = Random.Range(0, FootstepAudioClips.Length);
                AudioSource.PlayClipAtPoint(FootstepAudioClips[index], transform.TransformPoint(transform.position), FootstepAudioVolume);
            }
        }
    }

    private void OnLand(AnimationEvent animationEvent) {
        if (animationEvent.animatorClipInfo.weight > 0.5f) {
            AudioSource.PlayClipAtPoint(LandingAudioClip, transform.TransformPoint(transform.position), FootstepAudioVolume);
        }
    }

    public void HaltNavigation() {
        NavMeshAgent n;
        if (TryGetComponent<NavMeshAgent>(out n) && n.enabled){ //it's disabled for stationaries.
            agent.isStopped = true;
            if (nav != null)
                StopCoroutine(nav);
        }
    }
}
