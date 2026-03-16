using System.Collections;
using UnityEngine;

public class HueyPatrol : Patroller
{
    [SerializeField] public float desiredSpeed;

    private Vector3 startPos, endPos;
    private float lerpDist;
    [Range(0.0f, .5f)]
    [SerializeField] private float timeForWholeMovement;
    [SerializeField] private float slerpTime;
    private bool recalculatingNextMovement;
    private AudioSource chopperSFX;

    private void Start() {
        Init_Fields();
        gameObject.TryGetComponent_LogErrorOtherwise<AudioSource>(out chopperSFX, $"{gameObject.name}: I need an AudioSource component!");
        recalculatingNextMovement = true;
        currWaypointIndex = -1;
        nav = StartCoroutine(WaypointCoroutine());
    }

    /// <summary>
    /// Uses a coroutine to do it, because this is supposed to be called at Start(). At that point, another frame needs to go by before we
    /// can start the SFX.
    /// </summary>
    public void Start_ChopperSFX() {
        StartCoroutine(Start_ChopperSFX_AfterAFrame());
    }

    private IEnumerator Start_ChopperSFX_AfterAFrame() {
        yield return null;
        chopperSFX.enabled = true;
        chopperSFX.Play();
    }

    private void Update() {
        FightingCheck_UpdateFrame();
    }

    // Huey's health is checked every .1 seconds. This is called afterward.
    protected override void WaypointNav() {
        if (Waypoints.Count > 0 && recalculatingNextMovement) {
            StartALegOfMovement();
        }
    }

    protected override void Stop_Or_Continue(bool settingToGo) {
        if ((settingToGo && nav != null) || (!settingToGo && nav == null))
            return;
        if (settingToGo) {
            StartALegOfMovement();
            nav = StartCoroutine(WaypointCoroutine());
        }
        else {
            StopAllCoroutines();
            nav = null;
        }
    }

    private void StartALegOfMovement() {
        startPos = transform.position;
        currWaypointIndex = (currWaypointIndex + 1) % Waypoints.Count;
        endPos = Waypoints[currWaypointIndex].position;
        lerpDist = Vector3.Distance(startPos, endPos);
        timeForWholeMovement = lerpDist / desiredSpeed;
        StartCoroutine(Slerping_Coroutine());
        StartCoroutine(Lerping_Coroutine());
    }

    private IEnumerator Lerping_Coroutine() {
        recalculatingNextMovement = false;
        yield return transform.Lerp_Transform_ToAnotherSpot(Waypoints[currWaypointIndex].position, timeForWholeMovement);
        recalculatingNextMovement = true;
    }

    private IEnumerator Slerping_Coroutine() {
        var nextPos = Waypoints[currWaypointIndex];
        Vector3 relativePos = nextPos.position - transform.position;
        Quaternion targetRotation = Quaternion.LookRotation(relativePos, Vector3.up);

        yield return transform.Slerp_Transform(targetRotation, slerpTime);
    }
}