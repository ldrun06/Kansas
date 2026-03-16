using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using Cinemachine;
using Unity.VisualScripting.FullSerializer;
using StarterAssets;
using UnityEngine.AI;
using Unity.VisualScripting;

public class RescueGrimm : MonoBehaviour, IStartDialogue, IStartCutscene
{
    private NavMeshAgent sargeCinematicNMA;
    private Animator sargeCinematicAnim;
    private Animator grimmAnim;
    private int _animIDSpeed;
    private int _animIDGrimmStandsUp;
    private int _animIDGrimmLiesDown;
    private ThirdPersonController sargeController;
    [SerializeField] private GameObject Grimm;
    [SerializeField] private GameObject Sarge;
    [SerializeField] private GameObject SargeCinematic;
    [SerializeField] private SargeCinematic SargeCinematicScript;

    [SerializeField] private Transform shot1FocusObj;
    [SerializeField] private Transform shot2FocusObj;
    [SerializeField] private Transform shot3FocusObj;
    [SerializeField] private Transform shot4FocusObj;

    [SerializeField] private Transform shot1StartPos;
    [SerializeField] private Transform shot1EndPos;
    [SerializeField] private float shot1Time;
    [SerializeField] private Transform shot2StartPos;
    [SerializeField] private Transform shot2EndPos;
    [SerializeField] private float shot2Time;
    [SerializeField] private Transform shot3StartPos;
    [SerializeField] private Transform shot3EndPos;
    [SerializeField] private float shot3Time;
    [SerializeField] private Transform shot4StartPos;
    [SerializeField] private Transform shot4EndPos;
    [SerializeField] private float shot4Time;

    [SerializeField] private Transform SargeCinematicStartPos;
    [SerializeField] private Transform SargeCinematicBridgeFirstGoalPos;
    [SerializeField] private Transform SargeCinematicBridgeSecondGoalPos;
    [SerializeField] private Transform Sarge_Outro_StartPos;
    [SerializeField] private Transform Sarge_EscortingGrimm_StartPos;
    [SerializeField] private Transform GrimmCinematicStartPos;
    [SerializeField] private Transform GrimmEscortStartPos;
    [SerializeField] private Transform FinalObjectiveLocation;

    public GlobalControl globalControl { get; set; }
    public CameraSequence CamSeq { get; set; }

    private string str1, str2, str3, str4, str5;
    private int t1, t2, t3, t4, t5;

    private void Start() {
        if (!SargeCinematic.TryGetComponent<Animator>(out sargeCinematicAnim))
            Debug.LogError("Sarge's cinematic doppelganger should have an Animator component!");
        _animIDSpeed = Animator.StringToHash("Speed");
        if (!SargeCinematic.TryGetComponent<NavMeshAgent>(out sargeCinematicNMA))
            Debug.LogError("Sarge's cinematic doppelganger should have a NavMeshAgent component!");
        if (!SargeCinematic.TryGetComponent<SargeCinematic>(out SargeCinematicScript))
            Debug.LogError("Sarge's cinematic doppelganger should have a SargeCinematic component!");
        if (!Sarge.TryGetComponent<ThirdPersonController>(out sargeController))
            Debug.LogError("Sarge should have a ThirdPersonController component!");

        if (!Grimm.TryGetComponent<Animator>(out grimmAnim))
            Debug.LogError("Grimm should have an Animator component!");
        _animIDGrimmStandsUp = Animator.StringToHash("GrimmStandsUp");
        _animIDGrimmLiesDown = Animator.StringToHash("GrimmLiesDown");

        globalControl = GameObject.Find("GlobalControl").GetComponent<GlobalControl>();

        str1 = $"<color={globalControl.playerHtml}>Colonel Grimm</color>!";
        str2 = $"<color={globalControl.playerHtml}>Sarge</color>, the <color={globalControl.playerHtml}>Bravo Company Commandos</color> have been captured by <color={globalControl.enemyHtml}>Plastro's army</color>.";
        str3 = $"<color={globalControl.playerHtml}>Bravo</color> can hold their own. <color={globalControl.playerHtml}>Colonel Grimm</color>, you're hurt. I'll get you to the helipad for evac.";
        str4 = $"It's just a 'plastic' wound. <color={globalControl.enemyHtml}>Plastro's army</color> has the helipad surrounded. There's no way out.";
        str5 = $"Yeah, we'll see about that.";
        t1 = 2;
        t2 = 5;
        t3 = 4;
        t4 = 5;
        t5 = 3;

        List<CameraShot> l = new List<CameraShot>(){
            new CameraShot(shot1StartPos, shot1EndPos, Grimm, shot1Time),
            new CameraShot(shot2StartPos, shot2EndPos, SargeCinematic, shot2Time),
            new CameraShot(shot3StartPos, shot3EndPos, Grimm, shot3Time),
            new CameraShot(shot4StartPos, shot4EndPos, SargeCinematic, shot4Time)
        };
        CamSeq = new CameraSequence(l);
    }

    private void OnTriggerEnter(Collider other) {
        if (string.Compare("Sarge", other.gameObject.name, System.StringComparison.OrdinalIgnoreCase) == 0) {
            if (!Sarge.TryGetComponent<Interactor>(out Interactor interactor))
                Debug.LogError("Sarge needs an Interactor component!");
            interactor.CutsceneController = this;
            interactor.CutsceneID = 1;
            Start_Cutscene(1);
        }
    }

    private IEnumerator Regulate_SargesMovement() {
        // cinematicSarge by now should have arrived. Best way to move characters in unity is through LERPing.
        sargeCinematicNMA.enabled = true;
        sargeCinematicNMA.isStopped = false;
        sargeCinematicAnim.SetFloat(_animIDSpeed, 1.7f);
        sargeCinematicNMA.SetDestination(SargeCinematicBridgeFirstGoalPos.position);
        while (sargeCinematicNMA.remainingDistance > .05f) {
            yield return null; // wait until next frame
        }

        //stop smoothly
        sargeCinematicNMA.SetDestination(SargeCinematic.transform.position);
        //lerp the anim speed for a smoother transition.
        float frames = -1f;
        float speed = 1.7f;
        while (frames <= 45f) {
            speed = Mathf.Lerp(1.7f, 0f, ++frames / 45f);
            sargeCinematicAnim.SetFloat(_animIDSpeed, speed);
            yield return null;// wait until next frame. This loop should execute 46 times.
        }
        sargeCinematicNMA.isStopped = true;

        yield return new WaitForSeconds(12f);// second, third and fourth frames should take 14 seconds.

        //get moving again, smoothly
        sargeCinematicNMA.SetDestination(SargeCinematicBridgeSecondGoalPos.position);
        sargeCinematicNMA.isStopped = false;
        //lerp the anim speed for a smoother transition.
        frames = -1f;
        speed = 0f;
        while (frames <= 45) {
            speed = Mathf.Lerp(0f, 1.7f, ++frames / 45f);
            sargeCinematicAnim.SetFloat(_animIDSpeed, speed);
            yield return null;// wait until next frame. This loop should execute 46 times.
        }

        while (sargeCinematicNMA.remainingDistance > .05f) {
            yield return null;
        }
        //stop
        sargeCinematicNMA.SetDestination(SargeCinematic.transform.position);
        sargeCinematicNMA.isStopped = true;
        sargeCinematicAnim.SetFloat(_animIDSpeed, 0f);
        sargeCinematicNMA.enabled = false;// so he can be moved later. NMAs have to be disabled.
    }

    private IEnumerator Cinematic_CamControl() {
        globalControl.SetActive_CinematicCam(true);
        foreach (CameraShot cs in CamSeq.shots) {
            globalControl.NewShot_ForCinematicCam(cs);
            while (!globalControl.ReadyForNextCamShot)
                yield return null;
        }
        End_Cutscene(1);
    }

    public void Start_Cutscene(int sceneID) {
        sargeController.ResetAllMovement();
        globalControl.Set_Visibility(false, Sarge);
        globalControl.Set_Visibility(true, SargeCinematic);
        StartCoroutine(Regulate_SargesMovement());

        Grimm.transform.position = GrimmCinematicStartPos.position;
        grimmAnim.SetBool(_animIDGrimmStandsUp, true);
        grimmAnim.SetBool(_animIDGrimmLiesDown, false);

        globalControl.SetActive_CinematicMode(true);
        Run_Dialogue(new string[] { str1, str2, str3, str4, str5 }, new float[] { t1, t2, t3, t4, t5 }, FactionHelper.Global_PlayerFactionSelection);
        StartCoroutine(Cinematic_CamControl());
    }

    public void End_Cutscene(int sceneID) {
        StopAllCoroutines();
        globalControl.StopAllCoroutines(); // to cleanly end the activity in case the Player skipped the cutscene.
        //The Coroutines would otherwise stop on their own.
        globalControl.SetActive_CinematicCam(false);
        globalControl.SetActive_CinematicMode(false);
        globalControl.DialogueCanvas.SetActive(false);// so the dialogue box disappears immediately when player skips dialogue.

        Reset_Sarge_OnMiniMap();
        StartCoroutine(this.Invisibly_Lerp_Transform_ToAnother_Spot_WithOptionalAction(GrimmEscortStartPos.position, Grimm.transform, 1f));
        globalControl.Set_CurrObjective_Name($"Find and rescue <color={globalControl.playerHtml}>Colonel Grimm</color>", $"Escort <color={globalControl.playerHtml}>Colonel Grimm</color> to the helipad.");
        globalControl.Set_CurrObjective_Location(FinalObjectiveLocation.position);
        globalControl.Toggle_ObjectiveUpdateMenu(true);
        if (!Grimm.TryGetComponent<MiniMapMember>(out MiniMapMember mmm))
            Debug.LogError($"{gameObject.name}: Grimm needs a MiniMapMember component! How else is Sarge going to find him on the map when they get separated?");
        mmm.SetUp_MiniMapImg();
        StartCoroutine(StartFollowingSarge_ThenDeactivate_WhenUnpaused());
        sargeController.ResetAllMovement(); // sets the 'interrupt' input to 'off' so the next cutscene isn't accidentally triggered.
        SargeCinematicScript.Lerp_SargeCinematic_ToNextSpot(Sarge_Outro_StartPos.position, false);
        StartCoroutine(this.Invisibly_Lerp_Transform_ToAnother_Spot_WithOptionalAction(Sarge_EscortingGrimm_StartPos.position, Sarge.transform, 1f, doIReappear: true,
            // meant to be called again
            (obj, b) => {
                obj.TryGetComponent_LogErrorOtherwise<PlayerInput>(out PlayerInput input, "Sarge needs a PlayerInput component!");
                if (b)
                    input.DeactivateInput();
                else
                    input.ActivateInput();
            }
        ));
    }

    public void Reset_Sarge_OnMiniMap() {
        if (!Sarge.TryGetComponent<MiniMapMember>(out MiniMapMember mmm))
            Debug.LogError($"{Sarge.name} needs a mini map member!");
        mmm.Remove_Member_FromMiniMap();
        mmm.SetUp_MiniMapImg();
    }

    private IEnumerator StartFollowingSarge_ThenDeactivate_WhenUnpaused() {
        yield return new WaitUntil(() => !GlobalControl.IsPaused);
        if (Grimm.TryGetComponent<FollowSarge>(out FollowSarge fs)) {
            fs.enabled = true;
            fs.StartOrStop_FollowingSarge(true);
        }
        else
            Debug.LogError("Grimm needs a FollowSarge component!");
        foreach (var c in GetComponents<Collider>())
            c.enabled = false; 
    }

    public void Run_Dialogue(string[] cards, float[] times, int faction) {
        globalControl.Run_DialogueSequence(cards, times, faction);
    }

    public void Run_FlashDialogue_Sequence(string card, float time, int faction) {
        // no-op
    }
}
