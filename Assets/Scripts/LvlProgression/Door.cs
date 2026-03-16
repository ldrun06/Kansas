using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Door : MonoBehaviour {
    [Tooltip("Works for People and Player layers.")]
    [SerializeField] public float minDistanceSargeOpensDoorAt;

    [Tooltip("Not really needed, but keeping for backward compatibility.")]
    [SerializeField] private Transform Sarge;
    [SerializeField] private Transform DoorHalf1;
    [SerializeField] private Transform DoorHalf2;
    [SerializeField] private Vector3 DoorHalf1_ClosePos;
    [SerializeField] private Vector3 DoorHalf1_OpenPos;
    [SerializeField] private Vector3 DoorHalf2_ClosePos;
    [SerializeField] private Vector3 DoorHalf2_OpenPos;
    [SerializeField] private float numFramesForOpenningClosingDoor;
    [SerializeField] private AudioSource doorMovementSFX;
    [SerializeField] private bool requiresSwitch;

    private bool isOpened, isMoving, peoplePresent;
    private float distance;

    // Update is called once per frame
    void Update()
    {
        //distance = Vector3.Distance(Sarge.position, transform.position);
        //if (!isMoving) {
        //    if (distance < minDistanceSargeOpensDoorAt && !isOpened) {
        //        StartCoroutine(Open_OrClose_Door(isOpening: true));
        //    }
        //    else if (distance > minDistanceSargeOpensDoorAt && isOpened) {
        //        peoplePresent = Physics.CheckSphere(transform.position, minDistanceSargeOpensDoorAt, (1 << 7));
        //        if (!peoplePresent) {
        //            StartCoroutine(Open_OrClose_Door(isOpening: false));
        //        }
        //    }
        //}
    }

    /// <summary>
    /// For when coroutines are interrupted. Sets the door to expected end result.
    /// </summary>
    /// <param name="isSettingOpen"></param>
    public void SetDoorOpenOrClosed(bool isSettingOpen) {
        DoorHalf1.localPosition = isSettingOpen ? DoorHalf1_OpenPos : DoorHalf1_ClosePos;
        DoorHalf2.localPosition = isSettingOpen ? DoorHalf2_OpenPos : DoorHalf2_ClosePos;
    }

    private void Start() {
        if (!requiresSwitch) StartCoroutine(PeopleCheck());
    }

    private IEnumerator PeopleCheck() {
        while (enabled) {
            peoplePresent = Physics.CheckSphere(transform.position, minDistanceSargeOpensDoorAt, ((1 << 7) | (1 << 3)));
            if (peoplePresent) {
                if (!isOpened && !isMoving) {
                    StartCoroutine(Open_OrClose_Door(isOpening: true));
                }
            }
            else if (isOpened && !isMoving) {
                StartCoroutine(Open_OrClose_Door(isOpening: false));
            }
            yield return new WaitForSeconds(.5f);
        }
    }

    public IEnumerator Open_OrClose_Door(bool isOpening) {
        Debug.Log($"Door Diags: {gameObject.name}: {(isOpening ? "opening" : "closing")} door.");
        isMoving = true;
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
        isMoving = false;
        isOpened = isOpening;
    }
}
