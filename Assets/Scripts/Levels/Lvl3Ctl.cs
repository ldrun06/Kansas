using StarterAssets;
using System.Collections;
using System.Collections.Generic;
using System.Net.WebSockets;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Animations.Rigging;

public class Lvl3Ctl : LevelController, IStartCutscene
{
    private int _animIDSargeCinematicSitting;
    private int _animIDSargeJumpsFromSit;
    private int _animIDSargeCinematicSpeed;
    private int _animIDSargeSkid;
    private int _animIDSargeDive;
    private int _animIDSpyTurnAround;
    private int _animIDSpyDive;
    private NavMeshAgent sargeCinematicNMA;
    private Animator spyAnim;

    [SerializeField] private GameObject sargeCinematic;
    [SerializeField] private GameObject spy;
    [SerializeField] private Animator grimmAnim;
    [SerializeField] private Animator sargeCinematicAnim;
    [SerializeField] private TwoBoneIKConstraint sargeCinematicIKConstraint;
    [SerializeField] private AudioSource SimulatedHueyInteriorNoise;
    [SerializeField] private Transform SargeSitsHereWhileLanding;
    [SerializeField] private Transform Sarge_JumpsHere_InIntro;
    [SerializeField] private Transform Sarge_WalksHere_InIntro;
    [SerializeField] private Transform Sarge_Outro_DiveRollStart;

    private string introStr1, introStr2, outroStr1, outroStr2;
    [SerializeField] private CameraShot introShot1, introShot2, introShot3, introShot4, introShot5, introShot6, introShot7, introShot8, introShot9, outroShot1, outroShot2, outroShot3, outroShot4;
    [SerializeField] private GameObject Huey;
    [SerializeField] private Transform Huey_Shot1_StartPosRot;
    [SerializeField] private Transform Huey_Shot1_EndPosRot;
    [SerializeField] private Transform Huey_Shot2_StartPosRot;
    [SerializeField] private Transform Huey_Shot2_EndPosRot;
    [SerializeField] private Transform Huey_Shot5_StartPosRot;
    [SerializeField] private Transform Huey_Shot5_EndPosRot;
    [SerializeField] private Transform Huey_Shot6_StartPosRot;
    [SerializeField] private Transform Huey_Shot6_EndPosRot;
    [SerializeField] private Transform Huey_Shot7_StartPosRot;
    [SerializeField] private Transform Huey_Shot7_EndPosRot;
    [SerializeField] private Transform Huey_Shot8_StartPosRot;
    [SerializeField] private Transform Huey_Shot8_EndPosRot;
    [SerializeField] private Transform Sarge_OutroShot1_StartPos;
    [SerializeField] private Transform Sarge_OutroShot1_EndPos;
    [SerializeField] private Transform Sarge_OutroShot3_StartPos;
    [SerializeField] private Transform Sarge_OutroShot3_EndPos;
    public CameraSequence CamSeq { get; set; }
    public GlobalControl globalControl { get => _gc; set => _gc = value; }

    public override void Start_Cutscene(int sceneID) {
        // there should be two cutscenes in Lvl3. The intro (sceneID 1),
        // and the ending (sceneID 2) when Sarge jumps into the Army Men portal.

        PlayMuzik_IfAvailable(sceneID);

        sargeInteractor.CutsceneController = this;
        sargeInteractor.CutsceneID = sceneID;

        if (sceneID == 1) {
            StartCoroutine(Run_Intro());
        }
        else {
            StartCoroutine(Run_Outro());
        }
    }

    // Start is called before the first frame update
    void Start() {
        _animIDSargeCinematicSitting = Animator.StringToHash("Sitting");
        _animIDSargeJumpsFromSit = Animator.StringToHash("JumpingFromSit");
        _animIDSargeCinematicSpeed = Animator.StringToHash("Speed");
        _animIDSpyTurnAround = Animator.StringToHash("Lvl3_Spy_TurnAround");
        _animIDSpyDive = Animator.StringToHash("Lvl3_Spy_Dive");
        _animIDSargeDive = Animator.StringToHash("Sarge_Cin_DiveRoll");
        _animIDSargeSkid = Animator.StringToHash("Lvl3_Sarge_Skidding");
        sargeCinematic.TryGetComponent_LogErrorOtherwise<NavMeshAgent>(out sargeCinematicNMA, $"{sargeCinematic}: I should have a NavMeshAgent component!");
        spy.TryGetComponent_LogErrorOtherwise<Animator>(out spyAnim, $"{spy}: I should have an Animator component!");
        introStr1 = $"<color={globalControl.playerHtml}>Colonel</color>, there's a <color={globalControl.spyHtml}>{globalControl.spyCol} tank</color> in the town below.";
        introStr2 = $"A <color={globalControl.spyHtml}>Spy</color>, no doubt. Apprehend him and bring him in for interrogation.";
        outroStr1 = "Stop! You're coming with me!";
        outroStr2 = "I've got a bad feeling about this...";

        List<CameraShot> l = new() {
            introShot1, introShot2, introShot3, introShot4, introShot5, introShot6, introShot7, introShot8, introShot9, outroShot1, outroShot2, outroShot3, outroShot4
        };
        CamSeq = new CameraSequence(l);

        Start_Cutscene(1);
    }

    // Update is called once per frame
    void Update()
    {

    }

    private IEnumerator Control_HueyAndSarge() {
        // We spawn a new Huey for each shot because Unity isn't able to spawn objects at precisely a desired location without a delay of few frames.
        // The object will be in hard-to-predict places for a few frames before it reaches the desired position.

        var hueyShot1 = Instantiate(Huey, Huey_Shot1_StartPosRot.position, Huey_Shot1_StartPosRot.rotation);
        cutsceneSpawns.Add(hueyShot1);
        yield return Lerp_Obj_PosAndRot(hueyShot1.transform, Huey_Shot1_StartPosRot, Huey_Shot1_EndPosRot, introShot1.time);
        DisableObjects_RendererAndSFX(hueyShot1);

        var hueyShot2 = Instantiate(Huey, Huey_Shot2_StartPosRot.position, Huey_Shot2_StartPosRot.rotation);
        cutsceneSpawns.Add(hueyShot2);
        yield return Lerp_Obj_PosAndRot(hueyShot2.transform, Huey_Shot2_StartPosRot, Huey_Shot2_EndPosRot, introShot2.time);
        DisableObjects_RendererAndSFX(hueyShot2);

        yield return new WaitForSeconds(introShot3.time + introShot4.time);

        var hueyShot5 = Instantiate(Huey, Huey_Shot5_StartPosRot.position, Huey_Shot5_StartPosRot.rotation);
        cutsceneSpawns.Add(hueyShot5);
        yield return Lerp_Obj_PosAndRot(hueyShot5.transform, Huey_Shot5_StartPosRot, Huey_Shot5_EndPosRot, introShot5.time);
        DisableObjects_RendererAndSFX(hueyShot5);

        var hueyShot6 = Instantiate(Huey, Huey_Shot6_StartPosRot.position, Huey_Shot6_StartPosRot.rotation);
        cutsceneSpawns.Add(hueyShot6);
        yield return Lerp_Obj_PosAndRot(hueyShot6.transform, Huey_Shot6_StartPosRot, Huey_Shot6_EndPosRot, introShot6.time);
        DisableObjects_RendererAndSFX(hueyShot6);

        var hueyShot7And8 = Instantiate(Huey, Huey_Shot7_StartPosRot.position, Huey_Shot7_StartPosRot.rotation);
        cutsceneSpawns.Add(hueyShot7And8);
        StartCoroutine(SpawnSarge_SittingInHuey(parentObj: hueyShot7And8));
        StartCoroutine(Sarge_JumpsOut());
        StartCoroutine(OkayBoots_StartWalking());
        yield return Lerp_Obj_PosAndRot(hueyShot7And8.transform, Huey_Shot7_StartPosRot, Huey_Shot7_EndPosRot, introShot7.time);
        yield return Lerp_Obj_PosAndRot(hueyShot7And8.transform, Huey_Shot8_StartPosRot, Huey_Shot8_EndPosRot, introShot8.time);
        DisableObjects_RendererAndSFX(hueyShot7And8);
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

    private IEnumerator Run_Intro() {
        // shot1: Huey flies past the mountains, toward the camera.
        // shot2: huey flies over the town.
        // shot3: Sarge points out the tank.
        // shot4: Grimm says to apprehend the Spy.
        // shot5: rotating shot of the tank from above.
        // shot6: huey flies away from the town, past camera, camera locked on huey.
        // shot7: Huey lands, Sarge jumps out.
        // shot8: (picks up where shot 7 left off) Huey takes off, Sarge walks forward.
        // shot9: (picks up where shot 8 left off) Camera moves behind him while focused on him.
        SetVisible_GameplaySarge(isSettingVisible: false);
        _gc.SetActive_CinematicMode(true);
        StartCoroutine(Control_HueyAndSarge());
        StartCoroutine(Run_IntroDialogue());
        StartCoroutine(Control_GrimmsAnimator());
        StartCoroutine(Disable_HueySound_InInterior());
        StartCoroutine(Cinematic_CamControl(0, 8));
        yield return new WaitForSeconds(introShot1.time + introShot2.time + introShot3.time + introShot4.time + introShot5.time + introShot6.time + introShot7.time + introShot8.time + introShot9.time);
        End_Cutscene(1);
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
            introShot3.time,
            introShot4.time
        };
        yield return new WaitForSeconds(introShot1.time + introShot2.time);
        Run_Dialogue(cards, times, FactionHelper.Global_PlayerFactionSelection);
    }

    private IEnumerator Control_GrimmsAnimator() {
        yield return new WaitForSeconds(introShot1.time + introShot2.time + introShot3.time);
        grimmAnim.SetLayerWeight(1, 1f);
        yield return new WaitForSeconds(introShot4.time);
        grimmAnim.SetLayerWeight(1, 0f);
        yield return null;
    }

    private IEnumerator Disable_HueySound_InInterior() {
        yield return new WaitForSeconds(introShot1.time + introShot2.time + introShot3.time + introShot4.time + 1f);
        SimulatedHueyInteriorNoise.enabled = false;
    }

    private IEnumerator SpawnSarge_SittingInHuey(GameObject parentObj) {
        sargeCinematic.TryGetComponent_LogErrorOtherwise<NavMeshAgent>(out NavMeshAgent nma, $"{sargeCinematic}: I should have a NavMeshAgent component!");
        nma.enabled = false;
        sargeCinematic.transform.parent = parentObj.transform;
        sargeCinematic.transform.localPosition = SargeSitsHereWhileLanding.localPosition;
        sargeCinematic.transform.localRotation = SargeSitsHereWhileLanding.localRotation;

        sargeCinematicAnim.SetBool(_animIDSargeCinematicSitting, true);
        yield return null;
    }

    private IEnumerator Sarge_JumpsOut() {
        yield return new WaitForSeconds(introShot7.time - .8f);
        sargeCinematicAnim.SetBool(_animIDSargeJumpsFromSit, true);
        sargeCinematicAnim.SetBool(_animIDSargeCinematicSitting, false);
        yield return new WaitForSeconds(.6f);

        sargeCinematic.transform.parent = null;
        yield return Lerp_Obj_PosAndRot(sargeCinematic.transform, sargeCinematic.transform, Sarge_JumpsHere_InIntro, 2.5f);
        sargeCinematicAnim.SetBool(_animIDSargeJumpsFromSit, false); // prevents animation loop
        sargeCinematicNMA.enabled = true;
    }

    private IEnumerator OkayBoots_StartWalking() {
        yield return new WaitForSeconds(introShot7.time + introShot8.time);
        // Sarge_JumpsOut() should have enabled the navmeshagent by now.
        sargeCinematicNMA.SetDestination(Sarge_WalksHere_InIntro.position);
        sargeCinematicAnim.SetFloat(_animIDSargeCinematicSpeed, 1.7f);
    }

    private IEnumerator Run_Outro() {
        SetVisible_GameplaySarge(isSettingVisible: false);
        Sarge.TryGetComponent_LogErrorOtherwise<ThirdPersonController>(out ThirdPersonController tpc, $"{Sarge}: I need a ThirdPersonController component!");
        tpc.ResetAllMovement();
        // shot1: Sarge runs out of the building and skids to a stop.
        // shot2: "Stop! You're coming with me." Spy turns around and dives into the Army Men portal.
        // shot3: Coming from behind the cam, Sarge runs to where Spy was and skids to a stop. Camera follows Sarge as he runs to portal.
        // shot4: "I've got a bad feeling about this..." Then he dives in.
        _gc.SetActive_CinematicMode(true);
        StartCoroutine(Cinematic_CamControl(9, 12));
        StartCoroutine(Run_OutroDialogue());
        StartCoroutine(ControlSarge_InOutro());
        StartCoroutine(ControlSpy_InOutro());
        yield return new WaitForSeconds(outroShot1.time + outroShot2.time + outroShot3.time + outroShot4.time);
        End_Cutscene(2);
    }

    private IEnumerator Run_OutroDialogue() {
        yield return new WaitForSeconds(outroShot1.time);
        Run_Dialogue(new string[] {outroStr1}, new float[] {outroShot2.time}, FactionHelper.Global_PlayerFactionSelection);
        yield return new WaitForSeconds(outroShot2.time + outroShot3.time);
        Run_Dialogue(new string[] { outroStr2 }, new float[] { outroShot4.time }, FactionHelper.Global_PlayerFactionSelection);
    }

    private IEnumerator ControlSarge_InOutro() {
        sargeCinematic.DoAction_Recursively_OnSelf_AndChildeObjects((obj) => {
            if (obj.TryGetComponent<Renderer>(out Renderer r))
                r.enabled = true;
        });
        sargeCinematicIKConstraint.weight = 1f;

        // shot 1
        sargeCinematicAnim.SetFloat(_animIDSargeCinematicSpeed, 4.5f);
        sargeCinematicNMA.enabled = true;
        sargeCinematicNMA.speed = 3f;
        sargeCinematicNMA.SetDestination(Sarge_OutroShot1_EndPos.position);
        yield return null; // wait for the remainingDistance to set to the expected value.
        yield return new WaitUntil(() => sargeCinematicNMA.remainingDistance < 2f);
        sargeCinematicAnim.SetFloat(_animIDSargeCinematicSpeed, 0.0f);
        sargeCinematicAnim.SetBool(_animIDSargeSkid, true);
        sargeCinematicIKConstraint.weight = 0f;
        yield return null; // allow the anim rig and the Animator to adjust.
        sargeCinematicAnim.SetBool(_animIDSargeSkid, false);// he needs to skid again later.

        // shot 2
        yield return new WaitForSeconds(outroShot2.time);

        //shot3
        sargeCinematicAnim.SetFloat(_animIDSargeCinematicSpeed, 6f);
        sargeCinematicNMA.speed = 4.5f;
        sargeCinematicNMA.SetDestination(Sarge_OutroShot3_EndPos.position);
        sargeCinematicIKConstraint.weight = 1f;
        yield return null; // allow the animator (Mechanim, I guess) to transition.
        yield return new WaitUntil(() => sargeCinematicNMA.remainingDistance < 2f);
        sargeCinematicIKConstraint.weight = 0f;
        sargeCinematicAnim.SetFloat(_animIDSargeCinematicSpeed, 0f);
        yield return null; // allow the anim rig to adjust.
        sargeCinematicAnim.SetBool(_animIDSargeSkid, true);
        yield return null; // allow the animator (Mechanim, I guess) to transition.
        sargeCinematicAnim.SetBool(_animIDSargeSkid, false);
        yield return new WaitForSeconds(2f); // allow Sarge to skid

        // shot 4
        sargeCinematicIKConstraint.weight = 0f;
        sargeCinematicNMA.enabled = false;
        sargeCinematicAnim.applyRootMotion = true;
        yield return Lerp_Obj_PosAndRot(sargeCinematic.transform, Sarge_OutroShot3_EndPos, Sarge_Outro_DiveRollStart, 1f); // allows time for the anim rig and NMA to adjust.
        yield return new WaitForSeconds(2f);
        sargeCinematicAnim.SetBool(_animIDSargeDive, true);
    }

    private IEnumerator ControlSpy_InOutro() {
        yield return new WaitForSeconds(outroShot1.time + outroShot2.time);
        spyAnim.SetTrigger(_animIDSpyTurnAround);
        spyAnim.SetTrigger(_animIDSpyDive);
    }

    public void End_Cutscene(int sceneID) {
        StopMuzik_IfNeeded();
        // Make sure they're stopped in case the player interrupted the cutscene.
        StopAllCoroutines_Safely();
        _gc.StopAllCoroutines();
        foreach (GameObject obj in cutsceneSpawns)
            Destroy(obj);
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
            globalControl.EndMission(didSargeSucceed: true, lvlPlayed: 3);
        }
        else { // get Sarge's cinematic copy ready for the outro sequence.
            MiniMap.SetActive(true);
            sargeCinematic.TryGetComponent_LogErrorOtherwise<CharacterController>(out CharacterController cc, $"{sargeCinematic}: I need a CharacterController component!");
            cc.enabled = false;
            sargeCinematic.transform.position = Sarge_OutroShot1_StartPos.position;
            sargeCinematic.transform.rotation = Sarge_OutroShot1_EndPos.rotation;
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
