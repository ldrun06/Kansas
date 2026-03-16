using StarterAssets;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.InputSystem;

public class Lvl5Ctl : LevelController, IStartCutscene
{
    private int _animIDSpyCinematicSpeed;
    private int _animIDPlastroStartsPacing;
    private int _animIDSargeCinematicFreeFall;
    private int _animIDSargeCinematicOnRadio;

    [SerializeField] private Transform PlastroFinishesHisSceneHere;

    [SerializeField] private GameObject Fire_PS;
    [SerializeField] private List<Transform> BonesThatCatchFire;
    [SerializeField] private AudioClip RiffRescuedMoozik;
    [SerializeField] private float WayBackMusic_LoopDelay;

    [SerializeField] private Animator spyAnim;
    [SerializeField] private Animator grimmAnim;
    [SerializeField] private Animator plastroAnim;
    [SerializeField] private Material FactionColour;
    [SerializeField] private GameObject HueySFX;

    [SerializeField] private GameObject sargeCinematic;
    [SerializeField] private GameObject huey;
    [SerializeField] private GameObject spy;
    [SerializeField] private GameObject Riff;

    [SerializeField] private ThirdPersonController sargeController;
    [SerializeField] private GameObject guyPushedOutWindow;

    private string introStr1, introStr2, introStr3, introStr4, introStr5, introStr6, introStr7, introStr8,
        introStr9, introStr10, introStr11, introStr12, introStr13, introStr14, introStr15, introStr16,
        introStr17, introStr18, introStr19, introStr20;
    private string infiltrationStr1, infiltrationStr2, infiltrationStr3;
    private string rescueStr1, rescueStr2, rescueStr3, rescueStr4;
    private string outroStr1, outroStr2;
    private int _animIDSargeCinematicSpeed;
    private NavMeshAgent sargeCinematicNMA;
    private Animator sargeCinematicAnim;

    [SerializeField] private int numSecondsInTimer;
    private bool sargeReadyToTalk;
    [SerializeField] private VehicleExpl m80Expl;
    [SerializeField] private Renderer m80Shell;
    [SerializeField] private Collider EndLvlTrggr;
    [SerializeField] private List<Collider> Enc_OnTheWayBack;

    [Header("Portal Scene")]
    [SerializeField] private CameraShot portalShot1;
    [SerializeField] private CameraShot portalShot2;
    [Header("Fort Plastro Scene")]
    [SerializeField] private SkinnedMeshRenderer wavingFlagRenderer;
    [SerializeField] private Texture[] flagTextures;
    [SerializeField] private Material plastroPortraitMat;
    [SerializeField] private Texture[] portraitTextures;
    [SerializeField] private CameraShot fortPlastroShot1;
    [SerializeField] private CameraShot fortPlastroShot2, fortPlastroShot3, fortPlastroShot4, fortPlastroShot5, fortPlastroShot6, fortPlastroShot7, fortPlastroShot8, fortPlastroShot9, fortPlastroShot10;
    [Header("Incineration Scene")]
    [SerializeField] private CameraShot incinerationShot1;
    [SerializeField] private CameraShot incinerationShot2;
    [Header("Briefing Scene")]
    [SerializeField] private Texture[] vikkiPortraitTextures;
    [SerializeField] private Material vikkiPortraitMat;
    [SerializeField] private CameraShot briefingShot1;
    [SerializeField] private CameraShot briefingShot2, briefingShot3, briefingShot4;
    [Header("Dropoff Scene")]
    [SerializeField] private CameraShot dropOffShot1;
    [Header("Infiltration Scene")]
    [SerializeField] private CameraShot infilShot1;
    [Header("Rescue Scene")]
    [SerializeField] private CameraShot rescueShot1;
    [SerializeField] private CameraShot rescueShot2, rescueShot3, rescueShot4;
    [Header("Departure Scene")]
    [SerializeField] private CameraShot departureShot1;
    [SerializeField] private CameraShot departureShot2, departureShot3;

    [SerializeField] private GameObject Huey;
    [SerializeField] private GameObject HueyThatDropsOffSarge;

    [SerializeField] private Transform PortalScene_Sarge_StartPosRot;
    [SerializeField] private Transform PortalScene_Sarge_EndPosRot;
    [SerializeField] private Transform PortalScene_Spy_StartPosRot;
    [SerializeField] private Transform PortalScene_Spy_EndPosRot;
    [SerializeField] private Transform PortalScene_Huey_StartPosRot;
    [SerializeField] private Transform PortalScene_Huey_EndPosRot;

    [SerializeField] private Transform Outro_Pickup_RiffStartsHere;
    [SerializeField] private Transform Outro_Pickup_RiffEndsHere;
    [SerializeField] private Transform Outro_Pickup_CinSargeStartsHere;
    [SerializeField] private Transform Outro_Pickup_CinSargeEndsHere;

    [SerializeField] private Transform Grimm_GoesHere_ForBriefing;
    [SerializeField] private Transform Sarge_GoesHere_ForBriefing;

    [SerializeField] private Transform DropOffScene_Huey_SpawnPosRot;
    [SerializeField] private Transform GameplaySargeSpawnsHereAfterInfilScene;
    [SerializeField] private Transform GameplaySargeSpawnsHereAfterRescueScene;
    [SerializeField] private Transform CinSargeSpawnsHereForRescueScene;
    [SerializeField] private Transform CinSargeSpawnsHereForDepartureScene;
    [SerializeField] private Transform CinSargeSpawnsHereAtBeginningOfInfilScene;

    [SerializeField] private Transform Outro_CinSargeCopy_SpawnsHere;
    [SerializeField] private Transform Outro_RiffCopy_SpawnsHere;

    [SerializeField] private Transform GuyPushedOutWindow_SpawnsHere;
    [SerializeField] private Transform InfiltrationObjectiveMarker;
    [SerializeField] private Transform RescueObjectiveMarker;
    [SerializeField] private Transform DepartureObjectiveMarker;
    [SerializeField] private Transform DepartureScene_Huey_StartPosRot;
    [SerializeField] private Transform DepartureScene_Huey_LandingPosRot;
    [SerializeField] private Transform DepartureScene_Huey_EndPosRot;

    [Header("Riff's NavMeshAgent settings.")]
    [SerializeField] private float RiffNMASpeed;
    [SerializeField] private float RiffNMABaseOffset;
    [SerializeField] private float RiffNMAObstacleAvoidanceHeight;
    [SerializeField] private float RiffNMAAngularSpeed;
    [SerializeField] private float RiffNMAAcceleration;
    [SerializeField] private float RiffNMAStoppingDistance;
    [SerializeField] private bool RiffNMAAutoBrakingSetting;

    [Header("")]// just to organize this LevelController's Inspector settings.
    public bool RiffsFuseLit;
    public ParticleSystem m80smoke;
    [SerializeField] private List<SoldierSpawner> triggersOnTheWayBack;
    [SerializeField] private MusicUpdater areaOfTriumphantReturnWithRiff;

    public CameraSequence CamSeq { get; set; }

    [SerializeField] private GlobalControl _globalControl;

    public GlobalControl globalControl { get => _globalControl; set => _globalControl = value; }

    public void SetStartTime() {
        NumSecondsInTimer = numSecondsInTimer;
    }

    public override void Start_Cutscene(int sceneID) {
        sargeInteractor.CutsceneController = this;
        sargeInteractor.CutsceneID = sceneID;

        if (sceneID == 1) {
            StartCoroutine(Run_Intro());
        }
        else if (sceneID == 2) {
            StartCoroutine(Run_InfiltrationScene());
        }
        else if (sceneID == 3) {
            StartCoroutine(Run_RescueScene());
        }
        else if (sceneID == 4) {
            StartCoroutine(Run_DepartureScene());
        }
    }

    // Start is called before the first frame update
    void Start() {
        FactionColour.color = FactionHelper.UnityEngineColours[FactionHelper.Global_PlayerFactionSelection];
        _animIDSargeCinematicSpeed = _animIDSpyCinematicSpeed = Animator.StringToHash("Speed");
        _animIDPlastroStartsPacing = Animator.StringToHash("Lvl5_PlastroStartsPacing");
        _animIDSargeCinematicFreeFall = Animator.StringToHash("Lvl5_FreeFall");
        _animIDSargeCinematicOnRadio = Animator.StringToHash("Lvl5_OnRadio");
        sargeCinematic.TryGetComponent_LogErrorOtherwise<NavMeshAgent>(out sargeCinematicNMA, $"{sargeCinematic}: I should have a NavMeshAgent component!");
        sargeCinematic.TryGetComponent_LogErrorOtherwise<Animator>(out sargeCinematicAnim, $"{sargeCinematic}: I should have an Animator component!");
        introStr1 = $"Good job, <color={globalControl.playerHtml}>Sarge</color>! Perhaps interrogating this <color={globalControl.spyHtml}>{globalControl.spyCol} Spy</color> will reveal something about that strange energy field.";
        introStr2 = $"Last night's attack on the <color={globalControl.playerHtml}>{globalControl.playerCol} Army</color> was an excellently evil success!";
        introStr3 = $"<color={globalControl.enemyHtml}>General Plastro</color>...";
        introStr4 = "Yes, little man?";
        introStr5 = $"<color={globalControl.playerHtml}>Sergeant Hawk</color> and <color={globalControl.playerHtml}>Colonel Grimm</color> escaped and captured a <color={globalControl.spyHtml}>{globalControl.spyCol}</color> intelligence officer.";
        introStr6 = $"Also, <color={globalControl.playerHtml}>Sarge</color> found one of our <color={globalControl.spyHtml}>Portals</color>.";
        introStr7 = "What??!!";
        introStr8 = "Which reminds me...";
        introStr9 = $"<color={globalControl.enemyHtml}>Nikki</color>, I have a mission for you.";
        introStr10 = "So soon after my last one? I wanted to polish my plastic!";
        introStr11 = "Quit griping. Just because you're my daughter doesn't mean you can question orders!";
        introStr12 = "Okay, who's my new target?";

        introStr13 = $"This disturbing tape was sent to us by <color={globalControl.enemyHtml}>General Plastro</color> himself.";
        introStr14 = "It came with the formal demand for our surrender a few hours ago.";
        introStr15 = $"The <color={globalControl.spyHtml}>Spy</color> mentioned that hundreds of our <color={globalControl.playerHtml}>soldiers</color> were vaporized by that strange weapon in the tape.";
        introStr16 = $"And that many such weapons have been transported here from a parallel dimension. Through a device called a '<color={globalControl.spyHtml}>Portal</color>.'";
        introStr17 = $"A '<color={globalControl.spyHtml}>Portal</color>'. That must be what I chased the Spy through!";
        introStr18 = $"The <color={globalControl.spyHtml}>Spy</color> also revealed that the members of <color={globalControl.playerHtml}>Bravo Company</color> are being held at different enemy locations.";
        introStr19 = "Your first priority is to get your squad back together.";
        introStr20 = $"Start with the base where your bazooka man, <color={globalControl.playerHtml}>Riff</color>, is being held.";

        infiltrationStr1 = $"<color={globalControl.playerHtml}>Sly Fox</color>, this is <color={globalControl.playerHtml}>Bravo Leader</color>. Objective secured.";
        infiltrationStr2 = $"Well done. Now, locate and rescue <color={globalControl.playerHtml}>Riff</color>.";
        infiltrationStr3 = $"Be advised that reducing enemies prior to rescuing <color={globalControl.playerHtml}>Riff</color> will make your escape easier.";

        rescueStr1 = $"<color={globalControl.playerHtml}>Sarge</color>, man, what took you so long?";
        rescueStr2 = "I stopped to pick daisies by the latrine. What do you think? Let's high tail it out of here.";
        rescueStr3 = $"My hands are kinda shaky from all the torture, so I won't be much good with a weapon, <color={globalControl.playerHtml}>Sarge</color>.";
        rescueStr4 = "Then just stay with me. You'll be back in action in no time!";

        outroStr1 = $"<color={globalControl.playerHtml}>Sarge</color>, thanks, man. I owe you one.";
        outroStr2 = "Yeah, yeah. Save it for the movie.";

        Objectives = new List<string>() {
            "",
            $"Infiltrate the <color={globalControl.enemyHtml}>{globalControl.enemyCol} Base</color>.",
            $"Rescue <color={globalControl.playerHtml}>Riff</color>.",
            $"Return with <color={globalControl.playerHtml}>Riff</color> to the helipad."
        };

        List<CameraShot> l = new() {
            portalShot1, portalShot2, 
            fortPlastroShot1, fortPlastroShot2, fortPlastroShot3, fortPlastroShot4, fortPlastroShot5, fortPlastroShot6, fortPlastroShot7, fortPlastroShot8, fortPlastroShot9, fortPlastroShot10,
            briefingShot1, incinerationShot1, incinerationShot2,
            briefingShot2, briefingShot3, briefingShot4,
            dropOffShot1, 
            infilShot1,
            rescueShot1, rescueShot2, rescueShot3, rescueShot4,
            departureShot1 , departureShot2, departureShot3,
        };
        CamSeq = new CameraSequence(l);

        Start_Cutscene(1);
    }

    // Update is called once per frame
    void Update()
    {
        if (IsTimerRunning) {
            UpdateClock_fromUpdateMethod();
            if (!RiffsFuseLit) {
                RiffsFuseLit = true;
                StartCoroutine(BlowUpRiff_IfSargeDoesntRescueInTime());
            }
        }
    }

    private void SetCorrectTextures_InFortPlastro() {
        wavingFlagRenderer.material.mainTexture = flagTextures[FactionHelper.Global_EnemyFactionSelection];
        plastroPortraitMat.mainTexture = portraitTextures[FactionHelper.Global_EnemyFactionSelection];
    }

    private IEnumerator ControlPlastrosMovement() {
        yield return new WaitForSeconds(portalShot1.time + portalShot2.time + fortPlastroShot1.time + fortPlastroShot2.time + fortPlastroShot3.time);
        plastroAnim.SetTrigger(_animIDPlastroStartsPacing);
        yield return null;
        plastroAnim.ResetTrigger(_animIDPlastroStartsPacing);// not sure if this'll work. The trigger may not be reset in time.
        yield return new WaitForSeconds(fortPlastroShot4.time + fortPlastroShot5.time + fortPlastroShot6.time - .2f);
        Transform plastroShot6PosRot = plastroAnim.transform;
        yield return Lerp_Obj_PosAndRot(plastroAnim.transform, plastroShot6PosRot, PlastroFinishesHisSceneHere, .1f);
    }

    private void ControlMovement_InPortalScene() {
        sargeCinematicAnim.SetFloat(_animIDSargeCinematicSpeed, 1.5f);
        StartCoroutine(SetFloatToZero_WhenPointReached(sargeCinematicAnim, PortalScene_Sarge_EndPosRot, .05f, _animIDSargeCinematicSpeed));
        spyAnim.SetFloat(_animIDSpyCinematicSpeed, 1.8f);
        StartCoroutine(SetFloatToZero_WhenPointReached(spyAnim, PortalScene_Spy_EndPosRot, .05f, _animIDSargeCinematicSpeed));
        StartCoroutine(Lerp_Obj_PosAndRot(sargeCinematic.transform, PortalScene_Sarge_StartPosRot, PortalScene_Sarge_EndPosRot, 10f));
        StartCoroutine(Lerp_Obj_PosAndRot(spy.transform, PortalScene_Spy_StartPosRot, PortalScene_Spy_EndPosRot, 10f));
        StartCoroutine(Lerp_Obj_PosAndRot(huey.transform, PortalScene_Huey_StartPosRot, PortalScene_Huey_EndPosRot, 10f));
    }

    private IEnumerator Run_Intro() {
        SpawnGuyWhoGetsPushedOutWindow();
        StartCoroutine(Lerp_HueySound(Huey, 5f, 0f, 1f));
        PlayMuzik_IfAvailable(moozikID: 1);
        ControlMovement_InPortalScene();
        SetCorrectTextures_InFortPlastro();
        SetTexture_AccordingToGivenFaction(vikkiPortraitMat, vikkiPortraitTextures, FactionHelper.Global_PlayerFactionSelection);
        StartCoroutine(ControlPlastrosMovement());
        StartCoroutine(MoveGrimm_AndSarge_ToBriefingRoom());
        StartCoroutine(SpawnFires_OnPrisoners());
        StartCoroutine(ControlHuey_ThatDropsOffSarge());

        SetVisible_GameplaySarge(isSettingVisible: false);
        _globalControl.SetActive_CinematicMode(true);
        StartCoroutine(Run_IntroDialogue());
        //there are 19 shots in the intro.
        StartCoroutine(Cinematic_CamControl(0, 18));
        yield return new WaitForSeconds(portalShot1.time + portalShot2.time +
            fortPlastroShot1.time + fortPlastroShot2.time + fortPlastroShot3.time + fortPlastroShot3.time + fortPlastroShot4.time + fortPlastroShot5.time + fortPlastroShot6.time + fortPlastroShot7.time + fortPlastroShot8.time + fortPlastroShot9.time + fortPlastroShot10.time +
            incinerationShot1.time + incinerationShot2.time +
            briefingShot1.time + briefingShot2.time + briefingShot3.time + briefingShot4.time +
            dropOffShot1.time
            );
        End_Cutscene(1);
    }

    private IEnumerator  Run_InfiltrationScene() {
        sargeReadyToTalk = false;
        SargesFootstepVolumeSetting = sargeController.FootstepAudioVolume;
        sargeController.FootstepAudioVolume = 0f; // until EndCutscene(), we mute Sarge's footsteps because his gameplay version will land before his visible cinematic version does.
        // we need an extra second of the camera shot to allow for cinematic Sarge to spawn above. So 16 seconds of camera shot, 15 seconds of dialogue.
        sargeController.ResetAllMovement();

        Sarge.gameObject.DoAction_Recursively_OnSelf_AndChildeObjects((obj) => {
            if (obj.TryGetComponent<Renderer>(out Renderer r))
                r.enabled = false;
            if (obj.TryGetComponent<Faction>(out Faction faction))
                faction.FactionAssignment = FactionHelper.Global_EnemyFactionSelection;
            if (obj.TryGetComponent<VisiblePoint>(out VisiblePoint pnt))
                pnt.FactionAssignment = FactionHelper.Global_EnemyFactionSelection;// so Sarge isn't fired upon during the cutscene.
        });
        //StartCoroutine(this.Invisibly_Lerp_Transform_ToAnother_Spot_WithOptionalAction(CinSargeSpawnsHereAtBeginningOfInfilScene.position, sargeCinematic.transform, extraTimeForSpawning));
        //StartCoroutine(sargeCinematic.transform.Slerp_Transform(CinSargeSpawnsHereAtBeginningOfInfilScene, .5f));
        var infilSarge = GameObject.Instantiate(sargeCinematic, CinSargeSpawnsHereAtBeginningOfInfilScene.position, CinSargeSpawnsHereAtBeginningOfInfilScene.rotation);

        infilSarge.TryGetComponent_LogErrorOtherwise<Animator>(out Animator infilSargeAnim, $"{sargeCinematic}: My copy needs an Animator script!");
        infilSargeAnim.SetFloat(_animIDSargeCinematicSpeed, 0f);//prevent footstep sounds
        infilSargeAnim.SetBool(_animIDSargeCinematicFreeFall, true);

        infilSarge.TryGetComponent_LogErrorOtherwise<CharacterController>(out CharacterController cc, $"{sargeCinematic}: My copy needs a CharacterController!");
        cc.enabled = true;

        infilSarge.name = "SargeInfiltrationScene";
        cutsceneSpawns.Add(infilSarge);

        StartCoroutine(ControlSarge_InInfiltrationScene(infilSarge));
        _globalControl.SetActive_CinematicMode(true);
        StartCoroutine(Cinematic_CamControl(19, 19));
        yield return new WaitUntil(() => sargeReadyToTalk);
        Run_InfiltrationDialogue();

        yield return new WaitForSeconds(infilShot1.time );
        End_Cutscene(2);
    }

    private IEnumerator ControlSarge_InInfiltrationScene(GameObject infilSarge) {
        // Noticed an issue where about 1/10 of the time, Unity will move an object to NEAR where the code says to place it instead of AT that location.
        // I believe Unity can more reliably move objects if they're already close to their destination. That's why I'm both lerping and setting the position.
        // possibly will prevent the sporadic issue of Sarge spawning inside the cliff (i.e., NEAR where the code says to put him).
        infilSarge.DoAction_Recursively_OnSelf_AndChildeObjects((obj) => {
            if (obj.TryGetComponent<Renderer>(out Renderer r))
                r.enabled = true;
        });
        infilSarge.TryGetComponent_LogErrorOtherwise<Animator>(out Animator anim, $"{sargeCinematic}: my copy needs an Animator component!");
        infilSarge.transform.position = CinSargeSpawnsHereAtBeginningOfInfilScene.position;

        var grav = infilSarge.AddComponent<CharControllerGravity>();
        grav.Grounded = false;
        grav.GroundLayers = 1 << 6;
        grav.Gravity = -.05f;
        grav.GroundedRadius = .1f;
        grav.GroundedOffset = -.02f;
        yield return new WaitUntil(() => grav.Grounded);

        anim.SetBool(_animIDSargeCinematicFreeFall, false);
        infilSarge.transform.Rotate(new Vector3(-10, 0, 0));// To fix an issue with his foot sticking into the ground. I'm too lazy to fix the animation itself.
        yield return new WaitForSeconds(.5f);

        infilSarge.TryGetComponent_LogErrorOtherwise<SargeCinematic>(out SargeCinematic scs, $"{sargeCinematic}: My copy needs a SargeCinematic script!");
        scs.SetActive_RadioPackAndReceiver(true);

        anim.SetBool(_animIDSargeCinematicOnRadio, true);
        sargeReadyToTalk = true;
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
        string[] scene1Cards = new[] {
            introStr1,
        };
        float[] scene1Times = new[] {
            portalShot2.time
        };
        yield return new WaitForSeconds(portalShot1.time);// Sarge and the Spy are walking out of the portal and into the huey.
        Run_Dialogue(scene1Cards, scene1Times, FactionHelper.Global_PlayerFactionSelection);
        foreach (float f in scene1Times)
            yield return new WaitForSeconds(f);
        yield return new WaitForSeconds(fortPlastroShot1.time + fortPlastroShot2.time + fortPlastroShot3.time);// Camera is showing us Fort Plastro's front entrance.
        string[] scene2Cards = new[] {
            introStr2, introStr3, introStr4, introStr5, introStr6, introStr7, introStr8, introStr9, introStr10, introStr11, introStr12,
        };
        float[] scene2Times = new[] {
            7f, 2f, 2f, 7f, 4f, 4f, 3f, 4f, 4f, 6f, 4f // this needs to add up to same sum as the dialogue shots' lengths that take place in Ft. Plastro.
        };
        Run_Dialogue(scene2Cards, scene2Times, FactionHelper.Global_EnemyFactionSelection);
        foreach (float f in scene2Times) 
            yield return new WaitForSeconds(f);
        string[] scene4aCards = new[] { introStr13 };
        float[] scene4aTimes = new[] { briefingShot1.time };
        Run_Dialogue(scene4aCards, scene4aTimes, FactionHelper.Global_PlayerFactionSelection);
        yield return new WaitForSeconds(briefingShot1.time);
        yield return new WaitForSeconds(incinerationShot1.time + incinerationShot2.time);
        // scene3 is when the player faction prisoners are being cooked alive.
        string[] scene4bCards = new[] {
            introStr14, introStr15, introStr16, introStr17, introStr18, introStr19, introStr20,
        };
        float[] scene4bTimes = new[] {
            4f, 6f, 5f, 4f, 6f, 3f, 4f
        };
        Run_Dialogue(scene4bCards, scene4bTimes, FactionHelper.Global_PlayerFactionSelection);
    }

    private void SpawnGuyWhoGetsPushedOutWindow() {
        var haplessSoldier = GameObject.Instantiate(original: guyPushedOutWindow, parent: GuyPushedOutWindow_SpawnsHere);
        haplessSoldier.name = "HaplessSoldier";// This name is needed so Plastro's script can find it, and set an animation trigger.
        haplessSoldier.transform.localPosition = Vector3.zero;// No idea why, but Unity spawns him with a considerable offset from the parent.
        cutsceneSpawns.Add(haplessSoldier);
    }

    private void Run_InfiltrationDialogue() {
        // 15 secs
        string[] infilSceneCards = new string[] { infiltrationStr1, infiltrationStr2, infiltrationStr3 };
        float[] infilSceneTimes = new float[] { 5f, 5f, 5f };
        Run_Dialogue(infilSceneCards, infilSceneTimes, FactionHelper.Global_PlayerFactionSelection);
    }

    private IEnumerator MoveGrimm_AndSarge_ToBriefingRoom() {
        yield return new WaitForSeconds(portalShot1.time + portalShot2.time + 1f);// 1 second buffer JIC.
        yield return this.Invisibly_Lerp_Transform_ToAnother_Spot_WithOptionalAction(Grimm_GoesHere_ForBriefing.position, grimmAnim.transform, 1f);
        yield return this.Invisibly_Lerp_Transform_ToAnother_Spot_WithOptionalAction(Sarge_GoesHere_ForBriefing.position, sargeCinematic.transform, 1f);
    }

    private IEnumerator SpawnFires_OnPrisoners() {
        yield return new WaitForSeconds(1); // We start a little earlier, so we don't see the particle system initialize as soon as the cam cuts to the dying prisoners.
        GameObject fire;
        foreach (Transform bone in BonesThatCatchFire) {
            fire = GameObject.Instantiate(Fire_PS, bone.transform.position, Fire_PS.transform.rotation);
            fire.transform.localScale *= .05f;
            // I wanted parts of the soldier to catch fire, for realism, but the fire was getting bright too high up. So I lower it here.
            fire.transform.position += Vector3.down * .5f;
            fire.name = "Poor soldier on fire";
            cutsceneSpawns.Add(fire);
        }
    }

    private IEnumerator ControlHuey_ThatDropsOffSarge() {
        yield return new WaitForSeconds(portalShot1.time + portalShot2.time +
            fortPlastroShot1.time + fortPlastroShot2.time + fortPlastroShot3.time + fortPlastroShot3.time + fortPlastroShot4.time + fortPlastroShot5.time + fortPlastroShot6.time + fortPlastroShot7.time + fortPlastroShot8.time + fortPlastroShot9.time + fortPlastroShot10.time +
            incinerationShot1.time + incinerationShot2.time +
            briefingShot1.time + briefingShot2.time + briefingShot3.time + briefingShot4.time);
        // the animation plays as soon as this object is spawned.
        var tempHuey = GameObject.Instantiate(HueyThatDropsOffSarge, DropOffScene_Huey_SpawnPosRot.position, DropOffScene_Huey_SpawnPosRot.rotation);
        tempHuey.name = "tempHuey";
        StartCoroutine(Lerp_HueySound(tempHuey, 5f, 0f, 1f));
        cutsceneSpawns.Add(tempHuey);
    }

    private IEnumerator Run_RescueScene() {
        Set_ObjectiveCompleted_ForTriggerAreas();
        m80smoke.Stop();// it has to have started playing first by the time we reach this spot.
        sargeController.ResetAllMovement();
        sargeCinematic.DoAction_Recursively_OnSelf_AndChildeObjects((obj) => {
            if (obj.TryGetComponent<Renderer>(out Renderer r))
                r.enabled = true;
        });
        sargeCinematic.TryGetComponent_LogErrorOtherwise<Animator>(out Animator scAnim, $"{sargeCinematic}: I need an Animator component!");
        scAnim.SetFloat(_animIDSargeCinematicSpeed, 0f);

        _globalControl.SetActive_CinematicMode(true);
        StartCoroutine(Run_RescueDialogue());
        StartCoroutine(Cinematic_CamControl(20, 23));
        yield return new WaitForSeconds(rescueShot1.time + rescueShot2.time + rescueShot3.time  +  rescueShot4.time);
        End_Cutscene(sceneID: 3);
    }

    /// <summary>
    /// For each area trigger that requires an objective completed to be active, this sets that objective to the 'isCompleted' value.
    /// </summary>
    /// <param name="isCompleted">The updated value for the trigger's ObjectiveCompleted bool.</param>
    private void Set_ObjectiveCompleted_ForTriggerAreas() {
        foreach (var trigger in triggersOnTheWayBack) {
            trigger.ObjectiveCompleted = true;
        }
    }

    private void ControlMovement_InPickupScene() {
        var srgCopy = SpawnCopy(sargeCinematic, Outro_Pickup_CinSargeStartsHere, "sargeCopyOnGround");
        srgCopy.DoAction_Recursively_OnSelf_AndChildeObjects((obj) => {
            if (obj.TryGetComponent<Renderer>(out Renderer r))
                r.enabled = true;
        });
        srgCopy.TryGetComponent_LogErrorOtherwise<Animator>(out Animator srgAnim, $"{srgCopy.name}: I need an Animator component!");
        var rffCopy = SpawnCopy(Riff, Outro_Pickup_RiffStartsHere, "riffCopyOnGround");
        rffCopy.TryGetComponent_LogErrorOtherwise<Animator>(out Animator rffAnim, $"{rffCopy.name}: I need an Animator component!");
        rffCopy.TryGetComponent_LogErrorOtherwise<FollowSarge>(out FollowSarge fs, $"{rffCopy.name}: I need a FollowSarge component!");
        fs.enabled = false;
        fs.StopAllCoroutines();

        srgAnim.SetFloat(_animIDSargeCinematicSpeed, 1.6f);
        StartCoroutine(SetFloatToZero_WhenPointReached(srgAnim, Outro_Pickup_CinSargeEndsHere, minDistance: .05f, _animIDSargeCinematicSpeed));
        rffAnim.SetFloat(_animIDSpyCinematicSpeed, 1.8f);
        StartCoroutine(SetFloatToZero_WhenPointReached(rffAnim, Outro_Pickup_RiffEndsHere, minDistance: .05f, _animIDSargeCinematicSpeed));
        StartCoroutine(Lerp_Obj_PosAndRot(srgCopy.transform, Outro_Pickup_CinSargeStartsHere, Outro_Pickup_CinSargeEndsHere, departureShot1.time));
        StartCoroutine(Lerp_Obj_PosAndRot(rffCopy.transform, Outro_Pickup_RiffStartsHere, Outro_Pickup_RiffEndsHere, departureShot1.time));
    }

    private IEnumerator Run_DepartureScene() {
        grimmAnim.gameObject.DoAction_Recursively_OnSelf_AndChildeObjects((obj) => {
            if (obj.TryGetComponent<Renderer>(out Renderer r))
                r.enabled = false;
            if (obj.TryGetComponent<Collider>(out Collider c))
                c.enabled = false;
        });// moving Grimm 'out of the way' so we can spawn copies of Sarge and Riff in the simulated huey interior.

        var sargeCopy = SpawnCopy(sargeCinematic, Outro_CinSargeCopy_SpawnsHere, "sargeCopyAboardHuey", doISlerp: true, timeForRotation: .5f);
        sargeCopy.DoAction_Recursively_OnSelf_AndChildeObjects((obj) => {
            if (obj.TryGetComponent<Renderer>(out Renderer r))
                r.enabled = true;
        });
        var rfcpy = SpawnCopy(Riff, Outro_RiffCopy_SpawnsHere, "riffCopyAboardHuey", doISlerp: true, timeForRotation: .5f);

        float hueyLerpTime = .5f;
        this.Invisibly_Lerp_Transform_ToAnother_Spot_WithOptionalAction(DepartureScene_Huey_StartPosRot.position, Huey.transform, hueyLerpTime);
        yield return new WaitForSeconds(hueyLerpTime);
        ControlMovement_InPickupScene();
        sargeController.ResetAllMovement();

        _globalControl.SetActive_CinematicMode(true);
        StartCoroutine(Cinematic_CamControl(24, 26));
        yield return Lerp_Obj_PosAndRot(Huey.transform, DepartureScene_Huey_StartPosRot, DepartureScene_Huey_LandingPosRot, departureShot1.time);

        StartCoroutine(Run_DepartureDialogue());
        Sarge.DoAction_Recursively_OnSelf_AndChildeObjects((obj) => {// gameplay Sarge is still on the ground even though cinematic sarge is in the huey.
            if (obj.TryGetComponent<Renderer>(out Renderer r))// so we want gameplay sarge invisible.
                r.enabled = false;
        });
        yield return Lerp_Obj_PosAndRot(Huey.transform, DepartureScene_Huey_LandingPosRot, DepartureScene_Huey_EndPosRot, departureShot2.time + departureShot3.time);
        End_Cutscene(sceneID: 4);
    }

    private IEnumerator Run_DepartureDialogue() {
        string[] scene4Cards = new string[] { outroStr1, outroStr2 };
        float[] scene4Times = new float[] { departureShot2.time, departureShot3.time };
        Run_Dialogue(scene4Cards, scene4Times, FactionHelper.Global_PlayerFactionSelection);
        yield return new WaitForSeconds(departureShot2.time + departureShot3.time);
    }
    private IEnumerator Run_RescueDialogue() {
        string[] scene3Cards = new string[] { rescueStr1, rescueStr2, rescueStr3, rescueStr4 };
        float[] scene3Times = new float[] { rescueShot1.time, rescueShot2.time, rescueShot3.time, rescueShot4.time };
        Run_Dialogue(scene3Cards, scene3Times, FactionHelper.Global_PlayerFactionSelection);
        yield return new WaitForSeconds(rescueShot1.time + rescueShot2.time + rescueShot3.time + rescueShot4.time);
    }

    private IEnumerator BlowUpRiff_IfSargeDoesntRescueInTime() {
        yield return new WaitForSeconds((float) numSecondsInTimer);
        if (RiffsFuseLit) {// boom, Riff's dead, mission failed.
            m80Expl.StartExplode();// Riff should have a MissionFailsOnDespawn script. So when he dies, mission over.
            m80Shell.enabled = false;
            m80smoke.Stop();
        }
    }

    public void RunRiffWarning() {
        globalControl.Run_FlashDialogue_Sequence($"Death ray is activated. You need to secure the area (including both snipers) and rescue <color={globalControl.playerHtml}>Riff</color> before the time runs out!",
            5f, FactionHelper.Global_PlayerFactionSelection);
    }

    public void End_Cutscene(int sceneID) {
        StopMuzik_IfNeeded();
        // Make sure they're stopped in case the player interrupted the cutscene.
        StopAllCoroutines_Safely();
        _globalControl.StopAllCoroutines();
        foreach (GameObject obj in cutsceneSpawns)
            Destroy(obj);
        sargeCinematicScript.SetActive_AnimationRig(true, 0);
        sargeCinematicScript.SetActive_SargesRifle(true);
        sargeCinematicScript.SetActive_NavMeshAgent(false);
        sargeInteractor.CutsceneController = null;

        globalControl.SetActive_CinematicCam(false);
        globalControl.SetActive_CinematicMode(false);
        globalControl.DialogueCanvas.SetActive(false);// so the dialogue box disappears immediately when player skips dialogue.
        globalControl.Start_OrStop_Moozik(sceneID < 4);
        starterAssetsInputs.IsInPlayerActionMap = sceneID < 4;
        globalControl.Toggle_ObjectiveUpdateMenu(true);

        if (sceneID == 4) {  // mission is done
            globalControl.EndMission(didSargeSucceed: true, lvlPlayed: 3);
        }
        else {
            globalControl.Set_CurrObjective_Name(Objectives[sceneID - 1], Objectives[sceneID]);
            if (sceneID == 1) {
                globalControl.Set_CurrObjective_Location(InfiltrationObjectiveMarker.position);
            }
            else if (sceneID == 2) {//we're finishing the infiltration cutscene
                // Reset gameplay sarge's faction to the friendly faction. It was temporarily set to enemy, so that he doesn't get shot at.
                Sarge.gameObject.DoAction_Recursively_OnSelf_AndChildeObjects((obj) => {
                    if (obj.TryGetComponent<Faction>(out Faction faction))
                        faction.FactionAssignment = FactionHelper.Global_PlayerFactionSelection;
                    if (obj.TryGetComponent<VisiblePoint>(out VisiblePoint pnt))
                        pnt.FactionAssignment = FactionHelper.Global_PlayerFactionSelection;
                });
                sargeCinematicScript.SetActive_RadioPackAndReceiver(false);
                sargeController.FootstepAudioVolume = SargesFootstepVolumeSetting;
                if (sargeCinematic.TryGetComponent<CharControllerGravity>(out CharControllerGravity grav))
                    grav.enabled = false;
                StartCoroutine(this.Invisibly_Lerp_Transform_ToAnother_Spot_WithOptionalAction(GameplaySargeSpawnsHereAfterInfilScene.position, Sarge.transform, .25f, doIReappear: true,
                    (obj, b) => {
                        obj.TryGetComponent_LogErrorOtherwise<PlayerInput>(out PlayerInput input, "Sarge needs a PlayerInput component!");
                        if (b)
                            input.DeactivateInput();
                        else
                            input.ActivateInput();
                    }
                ));

                globalControl.Set_CurrObjective_Location(RescueObjectiveMarker.position);
                // get Sarge's cinematic copy ready for rescue scene.
                StartCoroutine(this.Invisibly_Lerp_Transform_ToAnother_Spot_WithOptionalAction(CinSargeSpawnsHereForRescueScene.position, sargeCinematic.transform, 1f, doIReappear: false));
                StartCoroutine(sargeCinematic.transform.Slerp_Transform(CinSargeSpawnsHereForRescueScene, 1f));
            }
            else if (sceneID == 3) {// we're finishing the rescue scene
                StartCoroutine(this.Invisibly_Lerp_Transform_ToAnother_Spot_WithOptionalAction(GameplaySargeSpawnsHereAfterRescueScene.position, Sarge.transform, .25f, doIReappear: true,
                    (obj, b) => {
                        obj.TryGetComponent_LogErrorOtherwise<PlayerInput>(out PlayerInput input, "Sarge needs a PlayerInput component!");
                        if (b)
                            input.DeactivateInput();
                        else
                            input.ActivateInput();
                    }
                ));

                var nma = Riff.AddComponent<NavMeshAgent>();
                nma.speed = RiffNMASpeed;
                nma.angularSpeed = RiffNMAAngularSpeed;
                nma.acceleration = RiffNMAAcceleration;
                nma.stoppingDistance = RiffNMAStoppingDistance;
                nma.autoBraking = RiffNMAAutoBrakingSetting;
                nma.baseOffset = RiffNMABaseOffset; 
                nma.height = RiffNMAObstacleAvoidanceHeight;
                Riff.TryGetComponent_LogErrorOtherwise<FollowSarge>(out FollowSarge fs, $"{Riff.name}: I need a FollowSarge component if I'm going to escape from this base!");
                fs.StartOrStop_FollowingSarge(startingToFollow: true);// make sure the NMA is added before you make this call.
                Riff.TryGetComponent_LogErrorOtherwise<Health>(out Health h, $"{Riff.name}: I need a Health component!");
                h.CurrHealth = 100f;// Riff's AIHealth component sets it based on the difficulty setting. But we need his health to be the same as Sarge's start health.

                globalControl.Set_CurrObjective_Location(DepartureObjectiveMarker.position);
                EndLvlTrggr.enabled = true;

                audioHandler.Change_MoozikClip(RiffRescuedMoozik);
                audioHandler.Start_OrStop_Moozik(isStarting: true, delayBetweenReplays: WayBackMusic_LoopDelay);

                foreach (Collider c in Enc_OnTheWayBack)
                    c.enabled = true;
                areaOfTriumphantReturnWithRiff.ObjectiveCompleted = true;

                // get Sarge's cinematic copy ready for pickup scene.
                StartCoroutine(this.Invisibly_Lerp_Transform_ToAnother_Spot_WithOptionalAction(CinSargeSpawnsHereForDepartureScene.position, sargeCinematic.transform, 1f, doIReappear: false));
            }
            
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
