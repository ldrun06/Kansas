using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class FollowSarge : MonoBehaviour
{
    [Tooltip("The goal being end of following Sarge, not the goal that makes him start following Sarge.")]
    public bool HaveReachedGoal;
    public float TimeInbetweenWaypointChecks;
    public float FollowViewRadius;
    public GameObject Sarge;

    private NavMeshAgent nma;
    private Health health;
    private Animator anim;
    private int _animIDGrimmFollowSarge;
    private int _animIDSpeed;
    [Tooltip("Controls which of the animator params will control whether he's idling, walking or running. Specified here to prevent confusion" +
        " with the 'Speed' multiplier of the Blend Tree. i.e., if that Speed multiplier is set to zero, the animation will be frozen instead of" +
        " our character in an idle animation.")]
    [SerializeField] private string animIDSpeed;
    [SerializeField] private Vector3 lastKnownPosOfSarge;
    [SerializeField] private float currentNMASpeed;
    [SerializeField] private float minFollowDistance = 1f;

    [SerializeField] private AudioClip[] FootstepAudioClips;
    [SerializeField][Range(0, 1)] private float FootstepAudioVolume = 0.5f;
    // Start is called before the first frame update
    void OnEnable()
    {
        lastKnownPosOfSarge = Sarge.transform.position;
        if (!TryGetComponent<Health>(out health))
            Debug.LogError($"{gameObject.name} needs a health component!");
        if (!TryGetComponent<Animator>(out anim))
            Debug.LogError($"{gameObject.name} needs an Animator component!");
        _animIDGrimmFollowSarge = Animator.StringToHash("FollowSarge");
        _animIDSpeed = Animator.StringToHash(animIDSpeed);
    }

    private void Update() {
        if (nma != null)
            currentNMASpeed = nma.velocity.magnitude;
        var dirTravel = Sarge.transform.position - transform.position;
        float targetAnimSpeed = Mathf.Clamp(currentNMASpeed, 0f, 6f);
        anim.SetFloat(_animIDSpeed, targetAnimSpeed);
    }

    /// <summary>
    /// I realize this is unused. I'm keeping this because it's cool.
    /// </summary>
    /// <param name="anim"></param>
    /// <param name="target"></param>
    /// <param name="timeForLerp"></param>
    /// <returns></returns>
    //private IEnumerator LerpSpeed(Animator anim, float target, float timeForLerp) {
    //    //lerping = true;
    //    float start = anim.GetFloat(_animIDSpeed);
    //    float timePassed = 0f;
    //    float current, proportion;
    //    while (timePassed < timeForLerp) {
    //        timePassed += Time.deltaTime;
    //        proportion = timePassed / timeForLerp;
    //        current = Mathf.Lerp(start, target, proportion);
    //        anim.SetFloat(_animIDSpeed, current);
    //        yield return null;
    //    }
    //    anim.SetFloat(_animIDSpeed, target);
    //    //lerping = false;
    //}

    private IEnumerator Follow_Routine() {
        WaitForSeconds w = new WaitForSeconds(TimeInbetweenWaypointChecks);
        while (health.CurrHealth > 0f && !HaveReachedGoal) {
            //Debug.Log($"{gameObject.name}: FollowSarge diags: I'm alive and I haven't reached my follow target");
            if (Physics.CheckSphere(transform.position, FollowViewRadius, (1 << 3))) {// should only interact with player layer.
                //Debug.Log($"{gameObject.name}: FollowSarge diags: Sarge is within {FollowViewRadius} of me.");
                if (Vector3.Distance(Sarge.transform.position, lastKnownPosOfSarge) > minFollowDistance) { // now check if the friendly NPC's destination needs to be updated
                   // Debug.Log($"{gameObject.name}: FollowSarge diags: Sarge's distance from his last known pos is greater than {minFollowDistance}.");
                    lastKnownPosOfSarge = Sarge.transform.position;
                    nma.SetDestination(lastKnownPosOfSarge);
                    nma.isStopped = false;
                }
            }
            yield return w;
        }
        yield return null;
    }

    /// <summary>
    /// Called from a different script.
    /// </summary>
    public void StartOrStop_FollowingSarge(bool startingToFollow) {
        if (startingToFollow) {
            if (!TryGetComponent<NavMeshAgent>(out nma))
                Debug.LogError($"{gameObject.name} needs a NavMeshAgent component!");
            if (anim == null)
                Debug.LogError($"{gameObject.name} needs an Animator component!");
            anim.SetTrigger(_animIDGrimmFollowSarge);
            //Debug.Log($"FollowSarge Diags: script has set the trigger for FollowSarge.");
            StartCoroutine(Follow_Routine());
        }
        else
            HaveReachedGoal = true;
    }

    private void OnFootstep(AnimationEvent animationEvent) {
        if (animationEvent.animatorClipInfo.weight > 0.5f) {
            this.Play_Footsteps(FootstepAudioClips, FootstepAudioVolume);
        }
    }
}
