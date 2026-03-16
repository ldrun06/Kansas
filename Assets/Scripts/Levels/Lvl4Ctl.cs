using StarterAssets;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Animations.Rigging;

public class Lvl4Ctl : LevelController, IStartCutscene
{
    public bool SpyCaptured;

    private int _animIDSargeDive;
    private int _animIDSpyWalking;
    [SerializeField] private float timeBeforeSargeTalks;
    private NavMeshAgent sargeCinematicNMA;
    private Animator spyAnim;
    [SerializeField] private GameObject tempCamFocus;
    [SerializeField] private GameObject portal;

    [SerializeField] private GameObject sargeCinematic;

    [SerializeField] private GameObject spy;
    [SerializeField] private Transform cinematicSpySpawnLoc;
    [SerializeField] private Transform cinematicSpyDest;
    [SerializeField] private float cinematicSpyMotionSpeed;

    [SerializeField] private Animator sargeCinematicAnim;
    [SerializeField] private AnimationClip sargeDiveRollClip;
    [SerializeField] private Transform whereSargeIsWhenDoneWithDiveRoll;
    [SerializeField] private TwoBoneIKConstraint sargeCinematicIKConstraint;

    private string introStr1, introStr2;
    [SerializeField] private CameraShot introShot1, introShot2a, introShot2b, introShot2c, introShot2d;
    // Shot1: Sarge rolls out of the portal. Cam zooms in. Sarge looks around.
    // Shot2:
    //      starting from a downward shot of Sarge from behind, cam moves up (2a). Then pans left (2b) and we see the Spy walking towards his waiting spot.
    //      Pans right (2c) for a wider view of the bathtub, then moves back down (2d) to Sarge's height.


    // Shot1: "What the..."
    // Shot2: "I don't think we're in Kansas anymore..."

    [SerializeField] private List<SpawnStationarySoldiersFromTrigger> triggersOnTheWayBack;
    public CameraSequence CamSeq { get; set; }

    [SerializeField] private GlobalControl _globalControl;
    public GlobalControl globalControl { get => _globalControl; set => _globalControl = value; }

    public override void Start_Cutscene(int sceneID) {
        PlayMuzik_IfAvailable(sceneID);

        sargeInteractor.CutsceneController = this;
        sargeInteractor.CutsceneID = sceneID;

        StartCoroutine(Run_Intro());
    }

    // Start is called before the first frame update
    void Start() {
        _animIDSpyWalking = Animator.StringToHash("Spy_MotionSpeed");
        _animIDSargeDive = Animator.StringToHash("Sarge_Cin_DiveRoll");
        sargeCinematic.TryGetComponent_LogErrorOtherwise<NavMeshAgent>(out sargeCinematicNMA, $"{sargeCinematic}: I should have a NavMeshAgent component!");
        spy.TryGetComponent_LogErrorOtherwise<Animator>(out spyAnim, $"{spy}: I should have an Animator component!");
        introStr1 = "What the...";
        introStr2 = "I don't think we're in Kansas anymore...";

        List<CameraShot> l = new() {
            introShot1, introShot2a, introShot2b, introShot2c, introShot2d
        };
        CamSeq = new CameraSequence(l);

        Start_Cutscene(1);
    }

    // Update is called once per frame
    void Update()
    {

    }

    /// <summary>
    /// For each area trigger that requires an objective completed to be active, this sets that objective to the 'isCompleted' value.
    /// </summary>
    /// <param name="isCompleted">The updated value for the trigger's ObjectiveCompleted bool.</param>
    public void Set_ObjectiveCompleted_ForTriggerAreas(bool isCompleted) {
        SpyCaptured = isCompleted;
        foreach (var trigger in triggersOnTheWayBack) {
            trigger.ObjectiveCompleted = isCompleted;
        }
    }

    // Render a cutscene spawn invisible and inaudible while we wait for EndCutscene() to destroy it.
    private void DisableObjects_RendererAndSFX(GameObject obj) {
        obj.DoAction_Recursively_OnSelf_AndChildeObjects((obj) => {
            if (obj.TryGetComponent<AudioSource>(out AudioSource a))
                a.volume = 0f;
            if (obj.TryGetComponent<Renderer>(out Renderer r))
                r.enabled = false;
        });
    }

    private void SetUp_CinematicSpy() {
        var cinematicSpy = GameObject.Instantiate(spy, cinematicSpySpawnLoc.transform.position, cinematicSpySpawnLoc.transform.rotation);
        if (cinematicSpy.TryGetComponent<NavMeshAgent>(out NavMeshAgent nma)) {
            nma.SetDestination(cinematicSpyDest.position);
        }
        if (cinematicSpy.TryGetComponent<Animator>(out Animator anim)) {
            anim.SetFloat(_animIDSpyWalking, cinematicSpyMotionSpeed);
        }
        cutsceneSpawns.Add(cinematicSpy);
    }

    private IEnumerator Run_Intro() {
        spy.DoAction_Recursively_OnSelf_AndChildeObjects((obj) => {
            if (obj.TryGetComponent<Renderer>(out Renderer r))
                r.enabled = false;
        });
        SetUp_CinematicSpy();
        SetVisible_GameplaySarge(isSettingVisible: false);
        StartCoroutine(Control_SargesDiveRoll());
        StartCoroutine(HidePortal());
        _globalControl.SetActive_CinematicMode(true);
        StartCoroutine(Run_IntroDialogue());
        StartCoroutine(Cinematic_CamControl(0, 4));
        yield return new WaitForSeconds(introShot1.time + introShot2a.time + introShot2b.time + introShot2c.time + introShot2d.time);
        sargeCinematicAnim.SetBool(_animIDSargeDive, false);
        End_Cutscene(1);
    }

    /// <summary>
    /// Make sure the transition length is as short as possible. I.e., RifleDiveRoll is at 100% before the transition back to Rifle-Idle-Walk-Run starts.
    /// </summary>
    /// <returns></returns>
    private IEnumerator Control_SargesDiveRoll() {
        sargeCinematicAnim.SetBool(_animIDSargeDive, true);
        yield return new WaitForSeconds(sargeDiveRollClip.length -.1f);
        StartCoroutine(sargeCinematic.transform.Lerp_Transform_ToAnotherSpot(whereSargeIsWhenDoneWithDiveRoll.position, .1f));
        sargeCinematicAnim.SetBool(_animIDSargeDive, false);
    }

    private IEnumerator Cinematic_CamControl(int start, int end) {
        globalControl.SetActive_CinematicCam(true);
        for (int i = start; i <= end; i++) {
            globalControl.NewShot_ForCinematicCam(CamSeq.shots[i]);
            while (!globalControl.ReadyForNextCamShot)
                yield return null;
        }
    }

    private IEnumerator Run_IntroDialogue() {
        string[] cards = new[] {
            introStr1,
            introStr2
        };
        float[] times = new[] {
            introShot2a.time,
            introShot2b.time + introShot2c.time
        };
        yield return new WaitForSeconds(timeBeforeSargeTalks);
        Run_Dialogue(cards, times, FactionHelper.Global_PlayerFactionSelection);
    }

    private IEnumerator HidePortal() {
        yield return new WaitForSeconds(introShot1.time + introShot2a.time);
        portal.DoAction_Recursively_OnSelf_AndChildeObjects((obj) => {
            if (obj.TryGetComponent<Renderer>(out Renderer renderer)) { 
                renderer.enabled = false;
            }
        });
    }

    protected override void StopAllCoroutines_Safely() {
        // add to this as-needed.
        StopAllCoroutines();
        portal.DoAction_Recursively_OnSelf_AndChildeObjects((obj) => {
            if (obj.TryGetComponent<Renderer>(out Renderer renderer)) {
                renderer.enabled = true;
            }
        });
    }

    public void End_Cutscene(int sceneID) {
        Destroy(tempCamFocus);
        portal.DoAction_Recursively_OnSelf_AndChildeObjects((obj) => {
            if (obj.TryGetComponent<Renderer>(out Renderer renderer)) {
                renderer.enabled = true;
            }
        });
        StopMuzik_IfNeeded();
        // Make sure they're stopped in case the player interrupted the cutscene.
        StopAllCoroutines_Safely();
        _globalControl.StopAllCoroutines();
        foreach (GameObject obj in cutsceneSpawns)
            Destroy(obj);
        spy.DoAction_Recursively_OnSelf_AndChildeObjects((obj) => {
            if (obj.TryGetComponent<Renderer>(out Renderer r))
                r.enabled = true;
        });
        sargeCinematicScript.SetActive_AnimationRig(true, 0);
        sargeCinematicScript.SetActive_SargesRifle(true);
        sargeCinematicScript.SetActive_NavMeshAgent(false);
        sargeInteractor.CutsceneController = null;
        globalControl.Set_CurrObjective_Name("", $"Find the <color={globalControl.spyHtml}>{globalControl.spyCol} Spy</color>");

        globalControl.SetActive_CinematicCam(false);
        globalControl.SetActive_CinematicMode(false);
        globalControl.DialogueCanvas.SetActive(false);// so the dialogue box disappears immediately when player skips dialogue.
        globalControl.Start_OrStop_Moozik(sceneID == 1);
        starterAssetsInputs.IsInPlayerActionMap = sceneID == 1;
        globalControl.Toggle_ObjectiveUpdateMenu(true);

        if (sceneID != 1) {  // mission is done
            globalControl.EndMission(didSargeSucceed: true, lvlPlayed: 4);
        }
        else {
            MiniMap.SetActive(true);
            sargeCinematic.TryGetComponent_LogErrorOtherwise<CharacterController>(out CharacterController cc, $"{sargeCinematic}: I need a CharacterController component!");
            cc.enabled = false;
            sargeCinematic.DoAction_Recursively_OnSelf_AndChildeObjects((obj) => {
                if (obj.TryGetComponent<Renderer>(out Renderer r))
                    r.enabled = false;
            });
            SetVisible_GameplaySarge(isSettingVisible: true);
            // call the function to set up Sarge's minimap icon.
            Reset_Sarge_OnMiniMap();
            audioHandler.Start_OrStop_Moozik(isStarting: true, 60f);
            globalControl.Reset_GameplayTimer(); // so the timer doesn't count the time passed in the intro.
        }
    }
}
