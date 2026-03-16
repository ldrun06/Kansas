using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.AI;

public class PrisonDoorOpenerSwitch : MonoBehaviour, IInteractible {

    [SerializeField] private Transform DoorHalf1;
    [SerializeField] private Transform DoorHalf2;
    [SerializeField] private Transform LeverArm;
    [SerializeField] private Transform LeverArmTargetRot;
    [SerializeField] private AudioSource doorMovementSFX;
    [SerializeField] private Vector3 DoorHalf1_ClosePos;
    [SerializeField] private Vector3 DoorHalf1_OpenPos;
    [SerializeField] private Vector3 DoorHalf2_ClosePos;
    [SerializeField] private Vector3 DoorHalf2_OpenPos;
    [SerializeField] private float numFramesForOpenningClosingDoor;
    [SerializeField] private LevelController lvlCtl;
    [SerializeField] private FollowSarge prisonersFollowSargeScript;
    [SerializeField] private string[] functionsToCall;
    [SerializeField] private float[] delaysForEachFunction;

    [Header("Prisoner's NMA Settings")]
    [SerializeField] private float PrisonerNMASpeed;
    [SerializeField] private float PrisonerNMABaseOffset;
    [SerializeField] private float PrisonerNMAObstacleAvoidance;
    [SerializeField] private float PrisonerNMAAngularSpeed;
    [SerializeField] private float PrisonerNMAAcceleration;
    [SerializeField] private float PrisonerNMAStoppingDistance;
    [SerializeField] private bool PrisonerNMAAutoBrakingSet;

    private float distance;

    public void InteractWithObject(GameObject player) {
        var targetRot = new Quaternion(0.946560085f, -0.00138327538f, 0.00138731196f, 0.322521627f);
        StartCoroutine(LeverArm.Slerp_Transform(LeverArmTargetRot, 1f));

        StartCoroutine(Open_OrClose_Door(isOpening: true));

        if (prisonersFollowSargeScript != null)// is there a prisoner in this building?
            StartCoroutine(Assign_NMA(prisonersFollowSargeScript.gameObject));
    }

    private IEnumerator Open_OrClose_Door(bool isOpening) {
        float frameCnt = 0, proportion;
        doorMovementSFX.Play();
        Vector3 leftStart, leftEnd, rightStart, rightEnd;
        leftStart = isOpening ? DoorHalf1_ClosePos : DoorHalf1_OpenPos;
        leftEnd = isOpening ? DoorHalf1_OpenPos : DoorHalf1_ClosePos;
        rightStart = isOpening ? DoorHalf2_ClosePos : DoorHalf2_OpenPos;
        rightEnd = isOpening ? DoorHalf2_OpenPos : DoorHalf2_ClosePos;
        while (frameCnt < numFramesForOpenningClosingDoor) {
            proportion = frameCnt++ / numFramesForOpenningClosingDoor;
            if (DoorHalf1 != null) DoorHalf1.localPosition = Vector3.Lerp(leftStart, leftEnd, proportion);
            if (DoorHalf2 != null) DoorHalf2.localPosition = Vector3.Lerp(rightStart, rightEnd, proportion);
            yield return null;
        }
        if (DoorHalf1 != null) DoorHalf1.localPosition = Vector3.Lerp(leftStart, leftEnd, 1f);
        if (DoorHalf2 != null) DoorHalf2.localPosition = Vector3.Lerp(rightStart, rightEnd, 1f);

        if (lvlCtl != null) {
            for (int itr = 0; itr < functionsToCall.Length; itr++) {
                lvlCtl.Invoke(functionsToCall[itr], delaysForEachFunction[itr]);
            }
        }
    }

    private IEnumerator Assign_NMA(GameObject prisoner) {
        var nma = prisoner.AddComponent<NavMeshAgent>();
        yield return null;// Sometimes Unity is slow to instantiate an object or component, resulting in a nullref.
        nma.speed = PrisonerNMASpeed;
        nma.angularSpeed = PrisonerNMAAngularSpeed;
        nma.acceleration = PrisonerNMAAcceleration;
        nma.stoppingDistance = PrisonerNMAStoppingDistance;
        nma.autoBraking = PrisonerNMAAutoBrakingSet;
        nma.baseOffset = PrisonerNMABaseOffset;
        nma.height = PrisonerNMAObstacleAvoidance;
        yield return null; //Give Unity a frame so the FollowSarge script isn't trying to use NMA too soon.
        prisonersFollowSargeScript.enabled = true;
        prisonersFollowSargeScript.StartOrStop_FollowingSarge(startingToFollow: true);
    }
}
