using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEditor.Experimental.GraphView;
using UnityEngine;
using static UnityEditor.Experimental.GraphView.GraphView;

public class Bug_Controller : MonoBehaviour
{
    private Animator _anim;
    private int _animIDAttacking;
    private int _animIDMoving;
    private CharacterController _characterController;
    private AudioSource audioSourceForBite;
    private Vector3 lookDir;
    private Vector3 lookFrom;
    private int PlayerObstacleOrPeopleMask;
    private int PlayerOrPeopleLayerMask;
    private bool isBiting;
    private bool isApproaching;
    private bool targetSighted;

    [Tooltip("Amount of time in between proximity checks. Saves CPU work.")]
    [SerializeField] private float timeBetweenChecks;
    [Tooltip("The factor applied to the ant's velocity vector.")]
    [SerializeField] private float movementSpeedMultiplier;
    [SerializeField] private float biteDamage;
    [Tooltip("For setting up the faction component that's added via this script. I want the ant to have the \"Hostile\" tag but still be in the Player faction. That way," +
        " it'll be attacked by NPCs and still attack the player. So I can't have the faction assignment determined by the tag like usual.")]
    [SerializeField] private GlobalControl gc;

    private Collider target;
    private Health targetHealth;

    private Predicate<Transform> IsTargetInBitingRange;

    [Tooltip("Sarge is no longer visible outside this range. Ants don't have good vision in this game.")]
    public float viewRadius;
    public float attackRange;
    [Tooltip("The ant's 'eyes'. His raycast is shot from here when trying to establish LOS.")]
    public float verticalAimOffset;

    // Start is called before the first frame update
    void Start()
    {
        IsTargetInBitingRange = (t) => Vector3.Distance(transform.position, t.position) < attackRange;
        _animIDAttacking = Animator.StringToHash("Attacking");
        _animIDMoving = Animator.StringToHash("Moving");
        PlayerObstacleOrPeopleMask = (1 << 3) | (1 << 6) | (1 << 7); // player, ground/opaque and people
        PlayerOrPeopleLayerMask = (1 << 3) | (1 << 7);
        lookFrom = transform.position + Vector3.up * verticalAimOffset;
        gameObject.TryGetComponent_LogErrorOtherwise<Animator>(out _anim, $"{gameObject.name}: I need an Animator component!");
        gameObject.TryGetComponent_LogErrorOtherwise<CharacterController>(out _characterController, $"{gameObject.name}: I need a Character Controller component!");
        gameObject.TryGetComponent_LogErrorOtherwise<AudioSource>(out audioSourceForBite, $"{gameObject.name}: I need an AudioSource component!");

        gameObject.TryGetComponent_LogErrorOtherwise<SoldierFaction>(out SoldierFaction f, $"{gameObject.name}: Ants needs a SoldierFaction component so they can be assigned " +
            $"to the Player faction. This is so that the hostile NPCs fire at the Ants.");
        f.FactionAssignment = FactionHelper.Global_PlayerFactionSelection;

        StartCoroutine(Ant_FOVRoutine());
        StartCoroutine(Combat_Routine());
    }

    // Update is called once per frame
    void Update() {
        
        // check if anyone in Player or People layers within range.
        // if so, check if the ant has a LOS on them.
        // if so, check if ant is not already attacking.
        // if not, move toward them with simplemove().
        // if in range, start attack coroutine if it's not already started.
        // if out of range, end attack coroutine.

        // so after LOS check, you'll need to see if the ant is in attack range before making the decision to move.
        //_characterController.SimpleMove(Vector3.right);// in an update method, this'll gradually move him in the given direction
        lookFrom = transform.position;
        if (isApproaching) {
            Vector3 targetPos = target.transform.position;
            Vector3 dirToMove = targetPos - transform.position;
            //Debug.Log($"{gameObject.name}: rotating to face toward {target.gameObject.name}");
            Vector3 lookHere = new Vector3(targetPos.x, transform.position.y, targetPos.z);
            transform.LookAt(lookHere, Vector3.up);
            var dist = Vector3.Distance(targetPos, transform.position);
            _characterController.SimpleMove(dirToMove * (movementSpeedMultiplier / dist));

            //Vector3 targetPos = target.transform.position;
            //Vector3 velToMove = (targetPos - transform.position).normalized;
            //transform.LookAt(targetPos, Vector3.up);
            //_characterController.SimpleMove(velToMove);
        }
    }

    private IEnumerator Ant_FOVRoutine() {
        while (enabled) {// expected to be disabled from the AntHealth script when it dies.
            if (Physics.CheckSphere(transform.position, viewRadius, PlayerOrPeopleLayerMask)) {
                target = GetNearestPlayerOrPeopleCollider();
                if (target != null) {
                    targetSighted = true;
                    var targetPos = target.transform.position;
                    lookDir = (targetPos - lookFrom).normalized;
                }
            }
            else {
                _anim.SetBool(_animIDAttacking, false);
                _anim.SetBool(_animIDMoving, false);
                targetSighted = false;
                target = null;
            }
            yield return new WaitForSeconds(timeBetweenChecks);
        }
    }

    private bool IsThereLOSOnPerson(Collider c) {
        if (Physics.Raycast(lookFrom, c.transform.position - lookFrom, out RaycastHit hit, viewRadius, PlayerObstacleOrPeopleMask)) {
            //Debug.Log($"Bug_Controller Diags: found {hit.collider.gameObject.name} in LOS check");
            int layer = hit.collider.transform.gameObject.layer;
            return (layer == 3 || layer == 7);
        }
        return false;
    }

    /// <summary>
    /// ASSUMES that there is at least one collider in the OverlapSphere.
    /// </summary>
    /// <returns>The nearest collider within the sphere.</returns>
    private Collider GetNearestPlayerOrPeopleCollider() {
        var antPos = transform.position;
        var nearbyPeopleOrPLayers = Physics.OverlapSphere(antPos, viewRadius, PlayerOrPeopleLayerMask);
        foreach (var collider in nearbyPeopleOrPLayers) {
            Debug.DrawLine(lookFrom, collider.transform.position, Color.blue, timeBetweenChecks);
        }
        Collider retVal = null;
        //Debug.Log($"AntController Diags: found an item in the CheckSphere(). Object's name: {retVal.gameObject.name}.");
        float minDistance = float.MaxValue;
        float distance = 0f;
        var visiblePeople = nearbyPeopleOrPLayers.Where(c => IsThereLOSOnPerson(c));
        foreach (Collider person in visiblePeople) {
            //Debug.Log($"Bug_Controller Diags: found {person.gameObject.name} in the CheckSphere() and it's visible");
            if ((distance = Vector3.Distance(person.transform.position, antPos)) < minDistance) {
                Debug.DrawLine(lookFrom, person.transform.position, Color.magenta, timeBetweenChecks);
                retVal = person;
                minDistance = distance;
            }
        }
        return retVal;
    }

    private Health GetHealthFromTarget() {
        //Debug.Log($"Bug_Controller Diags: {gameObject.name}: target's name is {target.name}");
        if (target.TryGetComponent<Health>(out targetHealth))
            return targetHealth;
        else if (target.TryGetComponent<VisiblePoint>(out VisiblePoint vp))
            return vp.CharactersHealthScript;
        else {
            //Debug.LogError($"Bug_Controller Diags: {gameObject.name}: I've detected an object that should have a " +
            //    $"Health script, but doesn't. Or maybe it's not in the right layer.");
            return null;
        }
    }

    private bool IsTargetSightedAndViable() {
        if (target != null) {
            if (targetSighted) {
                targetHealth = GetHealthFromTarget();
                //Debug.Log($"Bug_Controller Diags: {gameObject.name}: Ant_Controller diags: target '{target.name}' is sighted and has health.");
                return targetHealth.CurrHealth > 0;
            }
        }
        return false;
    }

    // The damage is meant to be done from an anim event.
    private void StartBiting() {
        isBiting = true;
        isApproaching = false;
        _anim.SetBool(_animIDAttacking, true);
        _anim.SetBool(_animIDMoving, false);
    }

    private void StartApproaching() {
        // seems redundant to include these bools, but I don't trust the animator to report the correct param states at the correct time.
        // e.g., I don't trust it to report that Moving is currently false when the creature isn't supposed to be moving.
        isBiting = false;
        isApproaching = true;
        _anim.SetBool(_animIDAttacking, false);
        _anim.SetBool(_animIDMoving, true);
    }

    private void StartIdling() {
        isBiting = false;
        isApproaching = false;
        _anim.SetBool(_animIDAttacking, false);
        _anim.SetBool(_animIDMoving, false);
    }

    /// <summary>
    /// Meant to be called once per frame.
    /// </summary>
    private void Approach_Update() {
        Vector3 targetPos = target.transform.position;
        Vector3 dirToMove = targetPos - transform.position;
        //Debug.Log($"{gameObject.name}: rotating to face toward {target.gameObject.name}");
        Vector3 lookHere = new Vector3(targetPos.x, transform.position.y, targetPos.z);
        transform.LookAt(lookHere, Vector3.up);
        _characterController.SimpleMove(dirToMove);
    }

    private IEnumerator Combat_Routine() {
        while (enabled) {
            if (IsTargetSightedAndViable()) {
                if (IsTargetInBitingRange(target.transform)) {
                    if (!isBiting) {
                        StartBiting();
                    }
                }
                else {
                    if (!isApproaching) {
                        StartApproaching();
                    }
                    //Approach_Update();
                }
            }
            else {
                StartIdling();
            }
            yield return new WaitForSeconds(timeBetweenChecks);
        }
    }

    /// <summary>
    /// Meant to be called from an AnimEvent.
    /// </summary>
    public void AntInflictsDamage() {
        //Debug.Log($"{gameObject.name}: Ant_Controller diags: targetHealth is: {(targetHealth == null ? "null" : targetHealth.CurrHealth)}");
        if (targetHealth != null && targetHealth.CurrHealth > 0f) {
            audioSourceForBite.Play();
            targetHealth.LastHitDir = 0;
            targetHealth.AdjustHealth(-biteDamage);
        }
    }
}