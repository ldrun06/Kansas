using StarterAssets;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices.WindowsRuntime;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.InputSystem;
using UnityEngine.VFX;

public class Lvl6Ctl : LevelController, IStartCutscene
{
    public GlobalControl globalControl { get => _gc; set => _gc = value; }
    [SerializeField] private GameObject Fire_PS;

    [SerializeField] private Animator grimmAnim;
    [SerializeField] private Material FactionColour;
    [SerializeField] private Transform Vikki;
    [SerializeField] private GameObject sargeCinematic;
    [SerializeField] private GameObject sargeCinematicUnarmed;
    [SerializeField] private GameObject huey;
    [SerializeField] private GameObject Hoover;

    [SerializeField] private ThirdPersonController sargeController;
    [SerializeField] private AnimationClip hooverStandingUpAnimClip;

    private int _animIDCinematicSargeCrawl, _animIDGrimmMotionSpeed, _animIDCinematicSalute, _animIDHooverStandsUp, _animIDHooverStartsFollowing, _animIDLvl6_OnRadio, _animIDTakesCover;
    private int _animIDSargeCinematicSpeed;
    private string introStr1, introStr2, introStr3, introStr4, introStr5, introStr6, introStr7, introStr8,
        introStr9, introStr10, introStr11, introStr12, introStr13, introStr14, introStr15, introStr16;
    private string rescueStr1, rescueStr2, rescueStr3, rescueStr4, rescueStr5, rescueStr6;
    private string splitOffStr1, splitOffStr2, splitOffStr3, splitOffStr4, splitOffStr5, splitOffStr6;
    private CameraSequence _camSeq;

    [SerializeField] private Collider EndLvlTrggr;

    [Header("Intro Scene")]
    [SerializeField] private CameraShot introShot1;
    [SerializeField] private CameraShot introShot2;
    [SerializeField] private CameraShot introShot3;
    [SerializeField] private CameraShot introShot4;
    [SerializeField] private CameraShot introShot5;
    [SerializeField] private CameraShot introShot6;
    [SerializeField] private CameraShot introShot7;
    [SerializeField] private CameraShot introShot8;
    [SerializeField] private CameraShot introShot9;
    [SerializeField] private CameraShot introShot10;
    [SerializeField] private CameraShot introShot11;
    [SerializeField] private CameraShot introShot12;
    [Header("Drop-off Scene")]
    [SerializeField] private CameraShot dropOffShot;
    [Header("Bridge Scene")]
    [SerializeField] private CameraShot bridgeShot1;
    [SerializeField] private CameraShot bridgeShot2;
    [SerializeField] private CameraShot bridgeShot3;
    [Header("Rescue Scene")]
    [SerializeField] private CameraShot rescueShot1;
    [SerializeField] private CameraShot rescueShot2;
    [SerializeField] private CameraShot rescueShot3;
    [SerializeField] private CameraShot rescueShot4;
    [SerializeField] private CameraShot rescueShot5;
    [Header("Split-off Scene")]
    [SerializeField] private CameraShot splitOffShot1;
    [SerializeField] private CameraShot splitOffShot2;
    [SerializeField] private CameraShot splitOffShot3;
    [SerializeField] private CameraShot splitOffShot4;
    [SerializeField] private CameraShot splitOffShot5;
    [SerializeField] private CameraShot splitOffShot6;
    [SerializeField] private CameraShot splitOffShot7;

    [SerializeField] private GameObject BadHuey;
    [SerializeField] private GameObject SmokingProjectile;
    [SerializeField] private AudioClip BazSound;
    [SerializeField] private GameObject HueyThatDropsOffSarge;

    [SerializeField] private Transform BridgeObjectiveMarker;
    [SerializeField] private Transform RescueObjectiveMarker;
    [SerializeField] private Transform PortalObjectiveMarker;
    [SerializeField] private Transform DropOffScene_Huey_SpawnPosRot;
    [Header("Intro")]
    [SerializeField] private Transform GrimmStartsHere;
    [SerializeField] private Transform GrimmWalksHere;
    [SerializeField] private Transform SargeSpawnsHere_InIntro;
    [SerializeField] private Transform SargeWalksHereAndSalutes;
    [SerializeField] private Transform VikkiRotatesHere;
    [SerializeField] private Transform VikkiSpiesHere;
    [Header("BridgeScene")]
    [SerializeField] private Transform BridgeScene_GameplaySargeSpawnsHere;
    [SerializeField] private Transform BridgeScene_CinematicSargeSpawnsHere;
    [SerializeField] private Transform BridgeScene_CinematicSargeWalksHere;
    [SerializeField] private Transform BridgeScene_CinematicSargeCrawlsHere;
    [SerializeField] private Transform BridgeScene_BadHueySpawnsHere;
    [SerializeField] private Transform BridgeScene_BadHueyTurnsHere;
    [SerializeField] private Transform BridgeScene_BadHueyMovesHere;
    [SerializeField] private Transform MissileSpawnsHere;
    [SerializeField] private Transform MissileMovesTowardHere; 
    [SerializeField] private VisualEffect FieryExplosion_VE; 
    [SerializeField] private ParticleSystem DestroyedBridge_PS;
    [SerializeField] private GameObject BridgeReg;
    [SerializeField] private GameObject BridgeDestroyed;
    [Header("Split-off Scene")]
    [SerializeField] private Transform Sarge_SpawnsHere_InSplitOffScene;
    [SerializeField] private Transform Hoover_SpawnsHere_InSplitOffScene;

    [Header("Hoover's NavMeshAgent settings.")]
    [SerializeField] private float HooverNMASpeed;
    [SerializeField] private float HooverNMABaseOffset;
    [SerializeField] private float HooverNMAObstacleAvoidanceHeight;
    [SerializeField] private float HooverNMAAngularSpeed;
    [SerializeField] private float HooverNMAAcceleration;
    [SerializeField] private float HooverNMAStoppingDistance;
    [SerializeField] private bool HooverNMAAutoBrakingSetting;
    private bool SargeHasCrawledAwayFromDestroyedBridge;
    private Animator hooverAnim;

    public CameraSequence CamSeq { get => _camSeq; set => _camSeq = value; }

    public override void Start_Cutscene(int sceneID) {
        sargeInteractor.CutsceneController = this;
        sargeInteractor.CutsceneID = sceneID;
        _gc.SetActive_CinematicMode(true);
        MiniMap.SetActive(false);

        if (sceneID == 1) {
            StartCoroutine(Control_Intro());
        }
        else if (sceneID == 2) {
            StartCoroutine(Control_BridgeScene());
        }
        else if (sceneID == 3) {// Hoover Rescued
            StartCoroutine(Control_RescueScene());
        }
        else if (sceneID == 4) {// Hoover sent back to base
            StartCoroutine(Control_SplitOffScene());
        }
    }

    // Start is called before the first frame update
    void Start() {
        FactionColour.color = FactionHelper.UnityEngineColours[FactionHelper.Global_PlayerFactionSelection];
        _animIDCinematicSalute = Animator.StringToHash("Salute");
        _animIDSargeCinematicSpeed = _animIDGrimmMotionSpeed = Animator.StringToHash("MotionSpeed");
        _animIDCinematicSargeCrawl = Animator.StringToHash("Crawl");
        _animIDHooverStandsUp = Animator.StringToHash("HvrStandsUp");
        _animIDHooverStartsFollowing = Animator.StringToHash("StartsFollowing");
        _animIDLvl6_OnRadio = Animator.StringToHash("Lvl6_OnRadio");
        _animIDTakesCover = Animator.StringToHash("TakesCover");

        introStr1 = $"The <color={globalControl.playerHtml}>{FactionHelper.FactionNames[FactionHelper.Global_PlayerFactionSelection]}</color> will fight on to defeat <color={globalControl.enemyHtml}>Plastro</color> and his 'super' weapons.";
        introStr2 = $"...aaaand CUT! That's a wrap.";
        introStr3 = $"Off the record... any idea where <color={globalControl.enemyHtml}>Plastro</color> is getting these 'super' weapons?";
        introStr4 = $"You know that's classified information, <color={globalControl.playerHtml}>Vikki</color>.";
        introStr5 = "Reporting as ordered, sir.";
        introStr6 = $"Hello, <color={globalControl.playerHtml}>Vikki</color>.";
        introStr7 = $"Hi, <color={globalControl.playerHtml}>Sarge</color>...";
        introStr8 = $"I think we're done, <color={globalControl.playerHtml}>Vikki</color>. But the <color={globalControl.enemyHtml}>{globalControl.enemyCol}</color> forces are closing in.";
        introStr9 = "Don't leave the compound. I don't want you in any danger.";
        introStr10 = "Oh, daddy. I can take care of myself.";
        introStr11 = $"<color={globalControl.enemyHtml}>Plastro</color> is transporting hundreds of weapons through the dimensional <color={globalControl.spyHtml}>Portal</color> for a massive attack against us.";
        introStr12 = $"Dimensional <color={globalControl.spyHtml}>Portal</color>...";
        introStr13 = $"Then we've got to locate the <color={globalControl.spyHtml}>Portals</color> and destroy them.";
        introStr14 = "We've located one of them near an enemy camp.";
        introStr15 = $"The same camp where they're holding your machine gunner - <color={globalControl.playerHtml}>Thick</color>, and <color={globalControl.playerHtml}>Hoover</color> - your minesweeper.";
        introStr16 = $"The camp is located in the middle of the Black Forest. Find it, then rescue <color={globalControl.playerHtml}>Thick</color> and <color={globalControl.playerHtml}>Hoover</color>.";

        rescueStr1 = $"<color={globalControl.playerHtml}>Hoover</color>! I thought you were captured!";
        rescueStr2 = $"I slipped away while the <color={_gc.enemyHtml}>{_gc.enemyCol}</color> guards were wrestling with <color={_gc.playerHtml}>Thick</color>!";
        rescueStr3 = $"Those goons forced him through some weird energy field back at the camp!";
        rescueStr4 = $"'Energy field'? A <color={_gc.spyHtml}>Portal</color>! You've gotta take me to it!";
        rescueStr5 = $"<color={_gc.playerHtml}>Sarge</color>, there's a problem with that. I'd have to sweep for mines to take you there, " +
            $"and I'm afraid my hand got shot while I was escaping...";
        rescueStr6 = $"Got you covered, <color={_gc.playerHtml}>Hoover</color>. Just stay close to me.";

        splitOffStr1 = $"<color={_gc.playerHtml}>Sly Fox</color>, this is <color={_gc.playerHtml}>Bravo Leader 1</color>. We've located the <color={_gc.enemyHtml}>{_gc.enemyCol}</color> camp. " +
            $"I have <color={_gc.playerHtml}>Private Hoover</color> with me now, sir.";
        splitOffStr2 = $"Good. Have <color={_gc.playerHtml}>Private Hoover</color> report back to the helipad for evac.";
        splitOffStr3 = $"Move out.";
        splitOffStr4 = $"You don't have to tell me twice, <color={_gc.playerHtml}>Sarge</color>!";
        splitOffStr5 = $"<color={_gc.playerHtml}>Hoover</color> said the <color={_gc.enemyHtml}>{_gc.enemyCol}</color> took <color={_gc.playerHtml}>Thick</color> through a " +
            $"<color={_gc.spyHtml}>Portal</color>.";
        splitOffStr6 = $"Find that <color={_gc.spyHtml}>Portal</color> and rescue <color={_gc.playerHtml}>Thick</color>.";

        Objectives = new List<string>() {
            "",
            $"Reach the bridge",
            $"Rescue <color={globalControl.playerHtml}>Hoover</color>.",
            $"Head to the <color={globalControl.spyHtml}>Portal</color>.",
            $"Enter the <color={globalControl.spyHtml}>Portal</color>."
        };

        List<CameraShot> l = new() {
            introShot1, // 8 secs Tan Republic will defeat General Plastro's super weapons...
            introShot2, // 4 secs
            introShot3, // 5 secs
            introShot4, // 5 secss
            introShot5, // panning shot. 2 secs
            introShot6, // 5 secs. Sarge comes in.
            introShot7, // 6 secs. Vikki responds to Sarge.
            introShot8, // 9 secs. Vikki told to leave, then she overconfidently says she can take care of herself.
            introShot9, // 8 secs. Grimm gives confidential info to Sarge.
            introShot10, // 6 secs. Vikki spies on them.
            introShot11, // 5 secs. Sarge says we've gotta destroy them.
            introShot12, // 12 secs. Grimm gives the mission to Sarge.Sssssssssssssssss

            dropOffShot, // 8 secs.

            bridgeShot1, // shot index 13. 4 secs. Sarge walks forward, oblivious to the danger to his left.
            bridgeShot2, // shot index 14. 2 secs. bad huey appears from around the corner
            bridgeShot3, // shot index 15. 6 secs. Sarge crawls off bridge. Explosion behind him. bad Huey flies overhead.

            rescueShot1, // 5 seconds. Hoover! I thought you were capture
            rescueShot2, // 6 secs. I slipped away... they forced him through a portal....
            rescueShot3, // 4 secs. You gotta take me to it...
            rescueShot4, // 6 secs. There's a problem with that...
            rescueShot5, // 4 secs. Got you covered... 

            splitOffShot1, // 8 secs. Sly fox this is...
            splitOffShot2, // 4 secs. Good job. Have Hoover...
            splitOffShot3, // 2 secs. Move out.
            splitOffShot4, // 4 secs. You don't have to...
            splitOffShot5, // 5 secs. Hoover said the Green took Thick through a....
            splitOffShot6, // 3 secs. Find that portal and...
            splitOffShot7, // 2 secs. Sarge takes cover.

        };
        CamSeq = new CameraSequence(l);

        Start_Cutscene(1);
    }

    // Update is called once per frame
    void Update()
    {
    }

    private IEnumerator SetFloatToZero_WhenPointReached(Animator anim, Transform destination, float minDistance) {
        yield return new WaitUntil(() => Vector3.Distance(anim.transform.position, destination.position) <= minDistance);
        anim.SetFloat(_animIDSargeCinematicSpeed, 0f);
    }

    public void RunHooverWarning() {
        _gc.Run_FlashDialogue_Sequence($"<color={_gc.playerHtml}>Hoover</color> is pinned down! Take out these five enemies before rescuing him!",
            8f, FactionHelper.Global_PlayerFactionSelection);
    }

    private IEnumerator Control_Intro() {
        StartCoroutine(ControlHuey_InDropOffScene());
        StartCoroutine(ControlGrimm_InIntro());
        StartCoroutine(ControlSarge_InIntro());
        StartCoroutine(ControlVikki_InIntro());
        PlayMuzik_IfAvailable(moozikID: 1);

        SetVisible_GameplaySarge(isSettingVisible: false);
        StartCoroutine(Run_IntroDialogue());
        //there are 13 shots in the intro.
        StartCoroutine(Cinematic_CamControl(0, 12, CamSeq));
        yield return new WaitForSeconds(introShot1.time + introShot2.time + introShot3.time + introShot4.time + introShot5.time + introShot6.time + introShot7.time +
            introShot8.time + introShot9.time + introShot10.time + introShot11.time + introShot12.time + dropOffShot.time
            );
        //yield return null;
        End_Cutscene(1);
    }

    private IEnumerator ControlHuey_InDropOffScene() {
        yield return new WaitForSeconds(introShot1.time + introShot2.time + introShot3.time + introShot4.time + introShot5.time + introShot6.time + introShot7.time +
            introShot8.time + introShot9.time + introShot10.time + introShot11.time + introShot12.time);
        var tempHuey = SpawnCopy(HueyThatDropsOffSarge, DropOffScene_Huey_SpawnPosRot, "ImDroppingOffSarge");
        StartCoroutine(Lerp_HueySound(tempHuey, 5f, 0f, 1f));
    }

    private IEnumerator ControlGrimm_InIntro() {
        yield return new WaitForSeconds(introShot1.time + introShot2.time + introShot3.time + introShot4.time + introShot5.time + introShot6.time + introShot7.time);
        grimmAnim.SetFloat(_animIDGrimmMotionSpeed, 2f);
        StartCoroutine(Lerp_Obj_PosAndRot(grimmAnim.transform, GrimmStartsHere, GrimmWalksHere, 3f));
        yield return new WaitUntil( () => Vector3.Distance(grimmAnim.transform.position, GrimmWalksHere.position) < .05f);
        grimmAnim.SetFloat(_animIDGrimmMotionSpeed, 0);
    }

    private IEnumerator ControlSarge_InIntro() {
        yield return new WaitForSeconds(introShot1.time + introShot2.time + introShot3.time + introShot4.time);
        var srgcnmtc = SpawnCopy(sargeCinematicUnarmed, SargeSpawnsHere_InIntro, "sargeIntro_Unarmed", true, .1f);
        srgcnmtc.TryGetComponent_LogErrorOtherwise<Animator>(out Animator anim, $"{srgcnmtc.gameObject.name}: I need an animator component!");
        anim.SetFloat(_animIDSargeCinematicSpeed, 2f);
        StartCoroutine(Lerp_Obj_PosAndRot(srgcnmtc.transform, SargeSpawnsHere_InIntro, SargeWalksHereAndSalutes, 2f));
        yield return new WaitUntil(() => Vector3.Distance(srgcnmtc.transform.position, SargeWalksHereAndSalutes.position) < .05f);
        anim.SetFloat(_animIDSargeCinematicSpeed, 0f);
        anim.SetTrigger(_animIDCinematicSalute);
    }

    private IEnumerator ControlVikki_InIntro() {
        yield return new WaitForSeconds(introShot1.time + introShot2.time + introShot3.time + introShot4.time + introShot5.time + introShot6.time);
        StartCoroutine(Vikki.Slerp_Transform(VikkiRotatesHere, 0.5f));
        yield return new WaitForSeconds(introShot7.time + introShot8.time);
        StartCoroutine(Lerp_Obj_PosAndRot(Vikki, VikkiRotatesHere, VikkiSpiesHere, 3f));
    }

    private IEnumerator Control_BridgeScene() {
        yield return null;
        StartCoroutine(Cinematic_CamControl(13, 15, CamSeq));
        audioHandler.Start_OrStop_Moozik(isStarting: false, 0f);
        PlayMuzik_IfAvailable(moozikID: 2);
        StartCoroutine(Control_SargesMovement_InBridgeScene());
        StartCoroutine(Control_BadHueys_Movement_AndSFX());
        StartCoroutine(Control_BadHueys_Missile());
        StartCoroutine(DestroyBridge());
        yield return new WaitUntil ( () => SargeHasCrawledAwayFromDestroyedBridge);
        End_Cutscene(2);
    }

    private IEnumerator Control_SargesMovement_InBridgeScene() {
        SargesFootstepVolumeSetting = sargeController.FootstepAudioVolume;
        sargeController.FootstepAudioVolume = 0f;
        sargeController.ResetAllMovement();

        Sarge.gameObject.DoAction_Recursively_OnSelf_AndChildeObjects((obj) => {
            if (obj.TryGetComponent<Renderer>(out Renderer r))
                r.enabled = false;
            if (obj.TryGetComponent<Faction>(out Faction faction))
                faction.FactionAssignment = FactionHelper.Global_EnemyFactionSelection;
            if (obj.TryGetComponent<VisiblePoint>(out VisiblePoint pnt))
                pnt.FactionAssignment = FactionHelper.Global_EnemyFactionSelection;// so Sarge isn't fired upon during the cutscene.
        });
        StartCoroutine(this.Invisibly_Lerp_Transform_ToAnother_Spot_WithOptionalAction(BridgeScene_GameplaySargeSpawnsHere.position, Sarge.transform, .01f, doIReappear: false));

        var srgCopy = SpawnCopy(sargeCinematic, BridgeScene_CinematicSargeSpawnsHere, "sargeCopyOnBridge", doISlerp: true, timeForRotation: .5f);
        srgCopy.DoAction_Recursively_OnSelf_AndChildeObjects((obj) => {
            if (obj.TryGetComponent<Renderer>(out Renderer r))
                r.enabled = true;
        });
        srgCopy.TryGetComponent_LogErrorOtherwise<Animator>(out Animator srgCopyAnim, $"{srgCopy.name}: I need an Animator component!");
        srgCopyAnim.SetFloat(_animIDSargeCinematicSpeed, 1.6f);// just a guess
        StartCoroutine(Lerp_Obj_PosAndRot(srgCopy.transform, BridgeScene_CinematicSargeSpawnsHere, BridgeScene_CinematicSargeWalksHere, bridgeShot1.time));
        StartCoroutine(SetFloatToZero_WhenPointReached(srgCopyAnim, BridgeScene_CinematicSargeWalksHere, minDistance: .05f));
        yield return new WaitUntil(() => Vector3.Distance(srgCopy.transform.position, BridgeScene_CinematicSargeWalksHere.position) < .05f);

        // crawl to his stop pos
        srgCopyAnim.SetBool(_animIDCinematicSargeCrawl, true);
        StartCoroutine(Lerp_Obj_PosAndRot(srgCopy.transform, BridgeScene_CinematicSargeWalksHere, BridgeScene_CinematicSargeCrawlsHere, bridgeShot3.time));
        yield return new WaitUntil(() => Vector3.Distance(srgCopy.transform.position, BridgeScene_CinematicSargeCrawlsHere.position) < .05f);
        SargeHasCrawledAwayFromDestroyedBridge = true;
    }

    private IEnumerator Control_BadHueys_Movement_AndSFX() {
        yield return new WaitForSeconds(bridgeShot1.time);
        var hueyCopy = SpawnCopy(BadHuey, BridgeScene_BadHueySpawnsHere, "bad huey", doISlerp: true, timeForRotation: .1f);
        StartCoroutine(Lerp_Obj_PosAndRot(hueyCopy.transform, BridgeScene_BadHueySpawnsHere, BridgeScene_BadHueyTurnsHere, bridgeShot2.time - 1f));
        var sfx = hueyCopy.AddComponent<AudioSource>();

        yield return new WaitUntil(() => Vector3.Distance(hueyCopy.transform.position, BridgeScene_BadHueyTurnsHere.position) < .05f);
        StartCoroutine(Lerp_Obj_PosAndRot(hueyCopy.transform, BridgeScene_BadHueyTurnsHere, BridgeScene_BadHueyMovesHere, bridgeShot3.time));
    }

    private IEnumerator Control_BadHueys_Missile() {
        yield return new WaitForSeconds(bridgeShot1.time + bridgeShot2.time - 1f);
        var missileCopy = SpawnCopy(SmokingProjectile, MissileSpawnsHere, "bad huey's missile");
        var smoke = missileCopy.transform.GetChild(0);
        smoke.transform.localScale *= 3f;//hueys missiles are smokier, right?
        var sfx = missileCopy.AddComponent<AudioSource>();
        sfx.clip = BazSound;
        sfx.Play();
        StartCoroutine(Lerp_Obj_PosAndRot(missileCopy.transform, MissileSpawnsHere, MissileMovesTowardHere, 1f));
        yield return new WaitUntil(() => Vector3.Distance(missileCopy.transform.position, MissileMovesTowardHere.position) < .05f);
        if (missileCopy != null){
            missileCopy.DoAction_Recursively_OnSelf_AndChildeObjects(obj => {
                if (obj.TryGetComponent<Renderer>(out Renderer r))
                    r.enabled = false;
            });
        }
    }

    private IEnumerator DestroyBridge() {
        yield return new WaitForSeconds(bridgeShot1.time + bridgeShot2.time);
        BridgeReg.SetActive(false);
        BridgeDestroyed.SetActive(true);
        DestroyedBridge_PS.Play();
        FieryExplosion_VE.enabled = true;
        FieryExplosion_VE.transform.localScale *= 3f;
        FieryExplosion_VE.Play();
    }

    private IEnumerator SetHooverToIdleAnim_WhenReady(float deltaTime) {
        yield return new WaitUntil( () => hooverAnim.GetCurrentAnimatorStateInfo(layerIndex: 0).IsName("standing_up"));
        //var stateInfo = hooverAnim.GetCurrentAnimatorStateInfo(layerIndex: 0);
        // you'd think I can just use stateInfo.normalizedTime, but I can't. I believe it's because it's only in the Update() method that normalizedTime
        // is updated. But there's no way to know for sure. To get around this strange Unity behaviour, I decided to use a timer instead.
       // while (stateInfo.normalizedTime < .95f) {
        while ((deltaTime += Time.deltaTime) < hooverStandingUpAnimClip.length) { 
            //Debug.Log("Delta time: " + deltaTime);
            yield return null;
        }
        hooverAnim.SetTrigger(_animIDHooverStartsFollowing);
    }

    private IEnumerator Control_RescueScene() {
        yield return null;

        var sargeFocusObj = new GameObject();
        sargeFocusObj.transform.parent = Sarge.transform;
        sargeFocusObj.transform.localPosition = Vector3.up * 1.8f; // Sarge's approximate height.
        cutsceneSpawns.Add(sargeFocusObj);
        rescueShot1.focusObj = rescueShot3.focusObj = rescueShot5.focusObj = sargeFocusObj;

        SargesFootstepVolumeSetting = sargeController.FootstepAudioVolume;
        sargeController.FootstepAudioVolume = 0f;
        sargeController.ResetAllMovement();

        StartCoroutine(Run_RescueDialogue());
        StartCoroutine(Cinematic_CamControl(16, 20, CamSeq));

        audioHandler.Start_OrStop_Moozik(isStarting: false, 0f);
        PlayMuzik_IfAvailable(moozikID: 3);

        Hoover.TryGetComponent_LogErrorOtherwise<Animator>(out hooverAnim, $"{Hoover.gameObject.name}: I need an animator component!");
        hooverAnim.SetTrigger(_animIDHooverStandsUp);
        float deltaTime = 0f;
        StartCoroutine(SetHooverToIdleAnim_WhenReady(deltaTime));

        yield return new WaitForSeconds(rescueShot1.time + rescueShot2.time + rescueShot3.time + rescueShot4.time + rescueShot5.time);
        End_Cutscene(sceneID: 3);
    }

    private IEnumerator Control_SplitOffScene() {
        yield return null;
        SargesFootstepVolumeSetting = sargeController.FootstepAudioVolume;
        sargeController.FootstepAudioVolume = 0f;
        sargeController.ResetAllMovement(); Sarge.gameObject.DoAction_Recursively_OnSelf_AndChildeObjects((obj) => {
            if (obj.TryGetComponent<Renderer>(out Renderer r))
                r.enabled = false;
        });

        audioHandler.Start_OrStop_Moozik(isStarting: false, 0f);
        PlayMuzik_IfAvailable(moozikID: 4);
        StartCoroutine(Run_SplitOffDialogue());
        StartCoroutine(Cinematic_CamControl(21, 27, CamSeq));
        Sarge.TryGetComponent_LogErrorOtherwise<ThirdPersonController>(out ThirdPersonController tpc, $"{Sarge.name}: I need a ThirdPersonController component!");
        // Make sure you set the ThirdPersonController's isProne bool to true at the end of this cutscene. Otherwise the cutscene won't be interruptible.
        // This is because of how the Interactor script (which handles the 'interrupt' bool) was written.
        // The below method was written to get Sarge into a prone posture early, so we don't see him awkwardly zip to a prone posture when gameplay resumes.
        // It's sort of 'raincheck' method. It assumes that the coder knows to set isProne to true at the end of the cutscene.
        tpc.SetCrouchedToFalse_AndProneAnimToTrue();

        var HvrCpy = SpawnCopy(Hoover, Hoover_SpawnsHere_InSplitOffScene, "hoover_copy_splitOffScene", doISlerp: true, timeForRotation: .05f);
        Destroy(Hoover);
        if (HvrCpy.TryGetComponent<FollowSarge>(out FollowSarge fs)) {
            fs.StopAllCoroutines();
            fs.enabled = false;
        }
        if (HvrCpy.TryGetComponent<NavMeshAgent>(out NavMeshAgent nma)) {
            nma.enabled = false;
        }
        HvrCpy.TryGetComponent_LogErrorOtherwise<Animator>(out Animator hooverAnim, $"{HvrCpy.gameObject.name}: I need an Animator component!");
        hooverAnim.SetTrigger(_animIDHooverStandsUp);
        hooverAnim.SetTrigger(_animIDHooverStartsFollowing);

        var grimmFocusObj = new GameObject();
        grimmFocusObj.transform.parent = grimmAnim.transform;
        grimmFocusObj.transform.localPosition = Vector3.up * 1.1f;
        cutsceneSpawns.Add( grimmFocusObj );
        splitOffShot2.focusObj = splitOffShot6.focusObj = grimmFocusObj;
        grimmAnim.SetTrigger(_animIDLvl6_OnRadio);

        var srgCpy = SpawnCopy(sargeCinematic, Sarge_SpawnsHere_InSplitOffScene, "sarge_copy_splitOffScene", doISlerp: true, timeForRotation: .05f);
        srgCpy.DoAction_Recursively_OnSelf_AndChildeObjects((obj) => {
            if (obj.TryGetComponent<Renderer>(out Renderer r))
                r.enabled = true;
        });
        srgCpy.TryGetComponent_LogErrorOtherwise<Animator>(out Animator sargeAnim, $"{srgCpy.gameObject.name}: I need an Animator component!");
        sargeAnim.SetBool(_animIDLvl6_OnRadio, true);
        srgCpy.TryGetComponent_LogErrorOtherwise<SargeCinematic>(out SargeCinematic scs, $"{sargeCinematic}: My copy needs a SargeCinematic script!");
        yield return null;// the RadioPackActions script will disable the radio pack in its Start() method. So we wait a frame for that to happen first.
        scs.SetActive_RadioPackAndReceiver(true);
        yield return new WaitForSeconds(splitOffShot1.time + splitOffShot2.time +  splitOffShot3.time);

        hooverAnim.SetTrigger(_animIDCinematicSalute);
        yield return new WaitForSeconds(splitOffShot4.time);
        HvrCpy.DoAction_Recursively_OnSelf_AndChildeObjects((obj) => {
            if (obj.TryGetComponent<Renderer>(out Renderer r))
                r.enabled = false;
        });

        yield return new WaitForSeconds(splitOffShot5.time + splitOffShot6.time);
        sargeAnim.SetTrigger(_animIDTakesCover);
        yield return new WaitForSeconds(splitOffShot7.time);
        End_Cutscene(sceneID: 4);
    }

    private IEnumerator Run_RescueDialogue() {
        // shot 2 contains strings 2 and 3, since Hoover is talking in both strings.
        yield return null;
        string[] scene3Cards = new[] {
            rescueStr1, rescueStr2, rescueStr3, rescueStr4, rescueStr5, rescueStr6
        };
        float[] scene3Times = new[] {
            rescueShot1.time, 4f, 5f, rescueShot3.time, rescueShot4.time, rescueShot5.time
        };
        Run_Dialogue(scene3Cards, scene3Times, FactionHelper.Global_PlayerFactionSelection);
    }

    private IEnumerator Run_IntroDialogue() {
        yield return null;
        // 16 intro strings, 12 intro shots. So 4 strings will not have their own shots.
        // total shot time before dropoff: 68
        // intro strings 1 through 6 have their own shots.

        // string 7, 8, 9, 10 and 11 share shots 7, 8 and 9. 
        // 3, 6, 4, 3, 7 

        // string 10. "I can take care of myself"
        // string 11. Grimm blurts out the classified info with Vikki listening nearby.
        // intro string 12 needs its own shot .shot 10. "Dimensional portal..."
        // intro string 13 needs its own shot. shot 11
        // intro strings 14 through 16 are in shot 12
        // 3, 6, 6

        string[] scene1Cards = new[] {
            introStr1, introStr2, introStr3, introStr4, introStr5, introStr6, introStr7, introStr8, introStr9, introStr10, introStr11, introStr12,
            introStr13, introStr14, introStr15, introStr16
        };
        float[] scene1Times = new[] {
            introShot1.time, introShot2.time, introShot3.time, introShot4.time, introShot5.time, introShot6.time, 3f, 6f, 4f,
            3f, 7f, introShot10.time, introShot11.time, 3f, 6f, 6f
        };
        Run_Dialogue(scene1Cards, scene1Times, FactionHelper.Global_PlayerFactionSelection);
    }
    private IEnumerator Run_SplitOffDialogue() {
        yield return null;
        string[] scene4Cards = new[] {
            splitOffStr1, splitOffStr2, splitOffStr3, splitOffStr4, splitOffStr5, splitOffStr6,
        };
        float[] scene4Times = new[] {
            splitOffShot1.time, splitOffShot2.time, splitOffShot3.time, splitOffShot4.time, splitOffShot5.time, splitOffShot6.time
        };
        Run_Dialogue(scene4Cards, scene4Times, FactionHelper.Global_PlayerFactionSelection);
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

        globalControl.SetActive_CinematicCam(false);
        globalControl.SetActive_CinematicMode(false);
        globalControl.DialogueCanvas.SetActive(false);// so the dialogue box disappears immediately when player skips dialogue.
        globalControl.Start_OrStop_Moozik(sceneID == 1); // the music is silent after the last three cutscenes of this level
        starterAssetsInputs.IsInPlayerActionMap = true;// this mission does not end with a cutscene
        globalControl.Toggle_ObjectiveUpdateMenu(true);

        globalControl.Set_CurrObjective_Name(Objectives[sceneID - 1], Objectives[sceneID]);
        if (sceneID == 1) {// intro being wrapped up
            globalControl.Set_CurrObjective_Location(BridgeObjectiveMarker.position);
        }
        else if (sceneID == 2) { // bridge has been blown up
            // Reset gameplay sarge's faction to the friendly faction. It was temporarily set to enemy, so that he doesn't get shot at.
            Sarge.gameObject.DoAction_Recursively_OnSelf_AndChildeObjects((obj) => {
                if (obj.TryGetComponent<Faction>(out Faction faction))
                    faction.FactionAssignment = FactionHelper.Global_PlayerFactionSelection;
                if (obj.TryGetComponent<VisiblePoint>(out VisiblePoint pnt))
                    pnt.FactionAssignment = FactionHelper.Global_PlayerFactionSelection;
                if (obj.TryGetComponent<Renderer>(out Renderer r)) // Sarge had to be moved earlier because the bridge was destroyed. Then he was set to invisible.
                    r.enabled = true;
            });
            sargeController.FootstepAudioVolume = SargesFootstepVolumeSetting;
            globalControl.Set_CurrObjective_Location(RescueObjectiveMarker.position);
            if (BridgeReg.activeSelf) { // player skipped the cutscene before the bridge could be destroyed
                BridgeReg.SetActive(false);
                BridgeDestroyed.SetActive(true);
            }
        }
        else if (sceneID == 3) {// we're finishing the rescue scene
            sargeController.FootstepAudioVolume = SargesFootstepVolumeSetting;

            var nma = Hoover.AddComponent<NavMeshAgent>();
            nma.speed = HooverNMASpeed;
            nma.angularSpeed = HooverNMAAngularSpeed;
            nma.acceleration = HooverNMAAcceleration;
            nma.stoppingDistance = HooverNMAStoppingDistance;
            nma.autoBraking = HooverNMAAutoBrakingSetting;
            nma.baseOffset = HooverNMABaseOffset;
            nma.height = HooverNMAObstacleAvoidanceHeight;

            hooverAnim.SetTrigger(_animIDHooverStartsFollowing);
            Hoover.TryGetComponent_LogErrorOtherwise<FollowSarge>(out FollowSarge fs, $"{Hoover.gameObject.name}: I need a FollowSarge component!");
            fs.enabled = true;
            fs.StartOrStop_FollowingSarge(startingToFollow: true);
        }
        else if (sceneID == 4) {
            sargeController.FootstepAudioVolume = SargesFootstepVolumeSetting;
            Sarge.TryGetComponent_LogErrorOtherwise<ThirdPersonController>(out ThirdPersonController tpc, $"{Sarge.name}: I need a ThirdPersonController component!");
            tpc.isProne = true;
            StartCoroutine(this.Invisibly_Lerp_Transform_ToAnother_Spot_WithOptionalAction(Sarge_SpawnsHere_InSplitOffScene.position, Sarge.transform, 0.05f, doIReappear: true,
                (obj, b) => {
                    obj.TryGetComponent_LogErrorOtherwise<PlayerInput>(out PlayerInput input, "Sarge needs a PlayerInput component!");
                    if (b)
                        input.DeactivateInput();
                    else
                        input.ActivateInput();
                }
            ));
        }
            
        MiniMap.SetActive(true);
        sargeCinematic.TryGetComponent_LogErrorOtherwise<CharacterController>(out CharacterController cc, $"{sargeCinematic}: I need a CharacterController component!");
        cc.enabled = false;
        sargeCinematic.DoAction_Recursively_OnSelf_AndChildeObjects((obj) => {
            if (obj.TryGetComponent<Renderer>(out Renderer r))
                r.enabled = false;
        });
        if (sceneID != 4)SetVisible_GameplaySarge(isSettingVisible: true);
        // call the function to set up Sarge's minimap icon.
        Reset_Sarge_OnMiniMap();
        audioHandler.Start_OrStop_Moozik(isStarting: true, 60f);
        globalControl.Reset_GameplayTimer(); // so the timer doesn't count the time passed in the intro.
        
    }
}
