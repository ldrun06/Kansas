using System;
using System.Collections;
using System.Linq;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Playables;

public class FieldOfView : MonoBehaviour {
    [SerializeField] public float aIViewDistance;
    [Tooltip("The character's \"eyes\". The height from where he's looking.")]
    public float verticalAimOffset;
    private Faction faction;
    private Collider[] surroundings;
    private Coroutine fovRoutine;
    private NavMeshAgent nma;

    public float radius;
    [Range(0, 180)]
    public float angle;

    [Tooltip("Remembered by an NPC as long as the target is a different faction and in view.")]
    public GameObject SightedTarget;
    private LayerMask peopleMask;
    private LayerMask playerMask;
    private LayerMask bugsMask;
    private float reactionDelay;
    public bool CanSeeEnemy;
    private Vector3 targetPos;

    private int CheckLOSLayer;
    private int playerLayer, grndOpqLayer, peopleLayer, bugsLayer;

    private void Start() {
        if ((playerLayer = LayerMask.NameToLayer("Player")) == -1)
            Debug.LogError("The 'Player' layer is missing.");
        if ((grndOpqLayer = LayerMask.NameToLayer("Ground/Opaque")) == -1)
            Debug.LogError("The 'Ground/Opaque' layer is missing.");
        if ((peopleLayer = LayerMask.NameToLayer("People")) == -1)
            Debug.LogError("The 'People' layer is missing.");
        if ((bugsLayer = LayerMask.NameToLayer("Bugs")) == -1)
            Debug.LogError("The 'Bugs' layer is missing.");
        CheckLOSLayer =  (1 << playerLayer) | (1 << grndOpqLayer) | (1 << peopleLayer) | (1 << bugsLayer);

        if (!TryGetComponent<Faction>(out faction))
            Debug.LogError($"{gameObject.name} needs a faction component if he has a FieldOfView component!");
        nma = GetComponent<NavMeshAgent>();
        peopleMask = LayerMask.GetMask("People");
        playerMask = LayerMask.GetMask("Player");
        bugsMask = LayerMask.GetMask("Bugs");
        switch (GlobalControl.AISpeed) {
            case GlobalControl.AISpeedSetting.Slow:
                reactionDelay = 2f;
                break;
            case GlobalControl.AISpeedSetting.ModerateSpeed:
                reactionDelay = 1f;
                break;
            case GlobalControl.AISpeedSetting.Quick:
                reactionDelay = 0.1f;
                break;
            default:
                reactionDelay = 0.1f;
                break;
        }
        if (TryGetComponent<Patrol>(out Patrol p)) {
            // Runners need to ignore their surroundings before they reach their destination, like in the original.
            if (p.IsStationary || p.IsPatrol) //neither means he's a runner. His RunToTarget script will eventually start his FOV coroutine.
                fovRoutine = StartCoroutine(FOVRoutine());
        }
        else if (!TryGetComponent<HueyPatrol>(out _) && gameObject.layer != playerLayer)
            Debug.LogError($"Non-player {gameObject.name} needs a Patrol component if he has a FieldOfView component!");
        else
            fovRoutine = StartCoroutine(FOVRoutine());
    }

    private void Update() {
        if (SightedTarget != null) {
            UpdateTargetPos();
        }
    }

    /// <summary>
    /// For precise tracking, so NPCs don't twitch and hesitate when Sarge moves.
    /// </summary>
    private void UpdateTargetPos() {
        targetPos = SightedTarget.transform.position;
    }

    private IEnumerator FOVRoutine() {
        //Debug.Log($"FOV Diags: reactionDelay is: {reactionDelay}");
        WaitForSeconds waitReact = new WaitForSeconds(reactionDelay);
        WaitForSeconds waitNormal = new WaitForSeconds(.2f);
        bool canSee = false; // stores whether the AI has spotted a hostile. 
        while (true) {
            //if (gameObject.name == "Sarge")Debug.Log($"{gameObject.name}: next iteration of FOVRoutine().");
            CanSeeEnemy = canSee;
            if (SightedTarget != null) { // engaged, so we keep checking the LOS.
                //if (gameObject.name == "Sarge") Debug.Log($"{gameObject.name}: engaged, so we keep checking the LOS.");
                canSee = CheckLOS_ForEnemies(targetPos);
                // CheckLOS sets the ref to null if no LOS can be established with en.
            }
            else if ( (surroundings = this.GetSurrounding_PeopleOrBugs(radius, peopleMask | playerMask | bugsMask)).Length > 0) { // unengaged, but someone is in range. Now find if he's in sight
                //Debug.Log($"FOV Diags: {gameObject.name}: checked surroundings. Found {surroundings.Length} possible targets.");
                //if (gameObject.name == "Sarge") Debug.Log($"{gameObject.name}: unengaged, but someone is in range. Now find if he's in sight.");
                foreach (Collider c in surroundings) {
                    if (canSee = CheckLOS_ForEnemies(c.transform.position)) break;
                }
                
            }
            else { // no known en, and no one within 3D range.
                Set_CanSeeEn(false);
                canSee = false;
            }
            if (canSee)
                yield return waitReact;
            else
                yield return waitNormal;
        }
    }

    public void StartOrStop_FOVCoroutine(bool isStarting) {
        if (isStarting)
            fovRoutine = StartCoroutine(FOVRoutine());
        else if (fovRoutine != null)
            StopCoroutine(fovRoutine);
    }

    public void Set_CanSeeEn(bool canSee) {
        CanSeeEnemy = canSee;
        if (!canSee) {
            //Debug.Log($"FOV Diags: {gameObject.name} sighted target set to null point 1");
            SightedTarget = null;
        }
    }

    /// <summary>
    /// Checks the Line of Sight and sets SightedTarget ref if able.
    /// </summary>
    /// <param name="objectInRange">The object within range.</param>
    /// <returns>Bool indicating whether a hostile has been sighted.</returns>
    private bool CheckLOS_ForEnemies(Vector3 targPos) {
        //Debug.Log($"{gameObject.name}: my obj in range is: {(objInRange == null ? "null" : objInRange.gameObject.name)}");
        Transform sighted;
        float dot;
        var lookFrom = transform.position + (Vector3.up * verticalAimOffset);
        Vector3 dirToTarget = (targPos - lookFrom).normalized;
        //if (Vector3.Angle(transform.forward, dirToTarget) < angle / 2) { //blue: within FOV 'cone'
        if ((dot = Vector3.Dot(transform.forward, dirToTarget)) > 0f && dot >= (1 - (angle / 180f) )) { 
            Debug.DrawLine(lookFrom, targPos, Color.blue, 2f);
            RaycastHit hit;
            if (Physics.Raycast(lookFrom, dirToTarget, out hit, aIViewDistance,
                CheckLOSLayer)) { // Raycast hits the 'Player' (3), 'People' (7) or 'Ground/Opaque' (6) layers.
                                   //Debug.Log($"{gameObject.name}: FOV Diags: the raycast hit {hit.transform.gameObject.name}.");
                sighted = hit.collider.transform;
                if (CheckIsIn_ATargetLayer(sighted.gameObject)) {
                    Debug.DrawLine(lookFrom, hit.transform.position, Color.magenta, 2f);// magenta: in LOS
                    if (Check_IsInEnemyFaction(sighted.gameObject)) {
                        Debug.DrawLine(lookFrom, hit.transform.position, Color.red, 2f);// red: hostile sighted
                        SightedTarget = sighted.gameObject;
                        return true;
                    }
                    else {
                        // not in enemy faction
                        //Debug.Log($"FOV Diags: {gameObject.name} sighted target set to null point 2");
                        SightedTarget = null;
                        return false;
                    }
                }
                else { // wrong layer
                    //Debug.Log($"FOV Diags: {gameObject.name} sighted target set to null point 3");
                    SightedTarget = null;
                    return false;
                }
            }
            else {// if something's blocking the view.
                //Debug.Log($"FOV Diags: {gameObject.name} sighted target set to null point 4");
                SightedTarget = null;
                return false;
            }
        } // outside the FOV cone.
        //Debug.Log($"FOV Diags: {gameObject.name} sighted target set to null point 5");
        SightedTarget = null;
        return false;
    }

    //if (!CheckIsIn_ATargetLayer(sighted.gameObject)) {  // if something's blocking the view
    //    SightedTarget = null;
    //    return false;
    ////}
    //if (Check_IsInEnemyFaction(objInRange)) { // found an enemy
    //    SightedTarget = sighted; // red: hostile sighted
    //    Debug.DrawLine(lookFrom, hit.transform.position, Color.red, 5f);
    //    return true;
    //}
    //            else {
    //                return false;
    //            }
    //        }
    //        else {
    //            SightedTarget = null;
    //            return false;
    //        }
    //    }
    //    else {
    //        SightedTarget = null;
    //        return false;
    //    }
    //}

    private bool CheckIsIn_ATargetLayer(GameObject target) {
        int layer = target.layer;
//        Debug.Log($"{gameObject.name}: Checking layers of {target.name}. Checking if {layer} is a target layer. " +
//$"Acceptable layers are: {LayerMask.NameToLayer("Player")}, {LayerMask.NameToLayer("People")}, {LayerMask.NameToLayer("Bugs")}");
        return layer == LayerMask.NameToLayer("Player") || layer == LayerMask.NameToLayer("People") || layer == LayerMask.NameToLayer("Bugs");
    }

    private bool Check_IsInEnemyFaction(GameObject bogey) {
        if (bogey.TryGetComponent<VisiblePoint>(out VisiblePoint vp)) {
            return faction.FactionAssignment != vp.FactionAssignment;
        }
        else if (bogey.TryGetComponent<SoldierFaction>(out SoldierFaction f)) {
            return faction.FactionAssignment != f.FactionAssignment;
        }
        else {
            Debug.LogError($"{gameObject.name}: my FOV script raycasted {bogey.name}, which shouldn't have been raycasted. It probably needs to be moved out of the " +
                "'People', 'Bugs' or 'Player' layers.");
            return false;
        }
    }
}
