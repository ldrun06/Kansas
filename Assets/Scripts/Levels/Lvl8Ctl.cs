using StarterAssets;
using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEditor.Animations;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.InputSystem;

public class Lvl8Ctl : LevelController, IStartCutscene {
    private int _animIDMotionSpeed, _animIDSargeCinematicFreeFall, _animIDSargeCinematicOnRadio, _animIDStandToProne, _animIDMoving,
        _animIDPeekingRoundCorner;
    private int spiderCnt;
    private float _timeSargeTookToJump, _timeSargeTookToPeek;

    private NavMeshAgent shrapNMA;
    private List<NavMeshAgent> spiderNMAs;
    private const string liberatedShrapName = "shrapLiberatedClone";

    [SerializeField] private TextMeshProUGUI shrapDiedMessage;
    [SerializeField] private AudioClip prisonCompoundClip;
    [SerializeField] private AudioClip moveOutClip;
    [SerializeField] private GameObject Shrap;
    [Tooltip("Need a separate one because of the MissionFailsOnDespawn script for the other Shrap. It's not as simple as removing that component.")]
    [SerializeField] private GameObject Shrap_Cutscenes;
    [SerializeField] private Material beanieMat;
    [SerializeField] private Texture[] beanieTexes;
    [SerializeField] private List<Collider> collidersThatGetInTheWayDuringInfilScene;
    [SerializeField] private List<GameObject> wayBackSpawners;
    [SerializeField] private AreaIsSecureChecker helipadSecureChecker;
    [SerializeField] private Vector3 Prisoner_CapsuleCentre_WhenEnteringSpiderOMatic;
    [SerializeField] private float Prisoner_CapsuleHeight_WhenEnteringSpiderOMatic;
    [SerializeField] private Vector3 Prisoner_CapsuleCentre_Normal;
    [SerializeField] private float Prisoner_CapsuleHeight_Normal;
    [SerializeField] private NavMeshAgent Prisoner_CutsceneNMA;
    [SerializeField] private NavMeshAgent Prisoner_CutsceneNMA2;
    [SerializeField] private NavMeshAgent Prisoner_CutsceneNMA3;
    [SerializeField] private GameObject Huey_DropsOff_Sarge;
    [SerializeField] private AudioSource Area7_Door1SFX;
    [SerializeField] private GameObject SpiderOMaticDoor1;
    [SerializeField] private Transform SpiderOMaticDoor1OpenPos;
    [SerializeField] private GameObject SpiderOMaticDoor2;
    [SerializeField] private Transform SpiderOMaticDoor2OpenPos;
    [SerializeField] private GameObject Spider_Example;
    [SerializeField] private float Spider_Speed;
    [SerializeField] private AudioSource simulatedHueySFX;
    [SerializeField] private GameObject Outro_Huey_SpawnTemplate;
    [SerializeField] private Collider EndLvlTrggr;
    [Tooltip("There's a chance that a door will close on Shrap during the escape part of the mission. This will " +
        "cause his NavMeshAgent to behave erratically. So we stop the doors from re-closing after the rescue scene" +
        " has taken place.")]
    [SerializeField] private List<DoorOpenerSwitch> DoorOpenerSwitches;

    [SerializeField] private List<GameObject> PrisonersBeforeSpiderOMatic;

    [Header("SoldiersGuardingShrap")]
    [SerializeField] private AIHealth Guard1;
    [SerializeField] private AIHealth Guard2;
    [SerializeField] private AIHealth Guard3;
    [SerializeField] private AIHealth Guard4;
    [SerializeField] private AIHealth Guard5;
    [SerializeField] private AIHealth Guard6;
    [SerializeField] private AIHealth Guard7;

    [Header("Objectives")]
    [SerializeField] private Transform BridgeObjectivePos;
    [SerializeField] private Transform SurgeSuppressorObjectivePos;
    [SerializeField] private Transform ShrapObjectivePos;
    [SerializeField] private Transform HelipadObjectivePos;

    [Header("Shots - Intro")]
    [SerializeField] private CameraShot introShot1;

    [Header("Shots - InfiltrationScene")]
    [SerializeField] private CameraShot infilShot1;
    [SerializeField] private CameraShot infilShot2;
    [SerializeField] private CameraShot infilShot3;

    [Header("Shots - SpiderScene")]
    [SerializeField] private CameraShot spiderShot1;
    [SerializeField] private CameraShot spiderShot2;
    [SerializeField] private CameraShot spiderShot3;
    [SerializeField] private CameraShot spiderShot4;
    [SerializeField] private CameraShot spiderShot5;
    [SerializeField] private CameraShot spiderShot6;

    [Header("Shots - Rescue Scene")]
    [SerializeField] private CameraShot rescueShot1;
    [SerializeField] private CameraShot rescueShot2;
    [SerializeField] private CameraShot rescueShot3;
    [SerializeField] private CameraShot rescueShot4;
    [SerializeField] private CameraShot rescueShot5;
    [SerializeField] private CameraShot rescueShot6;

    [Header("Shots - Outro")]
    [SerializeField] private CameraShot outroShot1;
    [SerializeField] private CameraShot outroShot2;
    [SerializeField] private CameraShot outroShot3;

    [Header("Cinematic Movement")]
    [SerializeField] private Transform HueyLandsHere_WhenSargeIsDroppedOff;
    [SerializeField] private Transform Sarge_MoveHere_AfterInfilScene;
    [SerializeField] private Transform CinSarge_SpawnsHere_InInfilScene;
    [SerializeField] private Transform SargeStandsHere_PeekingAtSpiderOMatic;
    [SerializeField] private Transform Prisoners_MarchHere_ThenStop;
    [SerializeField] private Transform Prisoners_CrawlHere_ToBecomeSpiders;
    [SerializeField] private Transform SpidersSpawnHere;
    [SerializeField] private List<Transform> SpidersDests;
    [SerializeField] private float minSlopeForRampRotation;
    [SerializeField] private Transform Prisoner1_LiberatedStartSpot;
    [SerializeField] private Transform Prisoner2_LiberatedStartSpot;
    [SerializeField] private Transform Prisoner3_LiberatedStartSpot;
    [SerializeField] private Transform LiberatedSpiderOMaticPrisonersDespawnHere;
    [SerializeField] private Transform Shrap_StandsHere_DuringRescueScene;
    [SerializeField] private Transform Shrap_StartsHere_AfterRescueScene;
    [SerializeField] private Transform Sarge_StandsHere_DuringRescueScene;
    [SerializeField] private Transform Sarge_StartsHere_AfterRescueScene;
    [SerializeField] private Transform CinSarge_StartsHere_InOutro;
    [SerializeField] private Transform CinSarge_WalksHere_InOutro;
    [SerializeField] private Transform Shrap_StartsHere_InOutro;
    [SerializeField] private Transform Shrap_WalksHere_InOutro;
    [SerializeField] private Transform CinSarge_SpawnsHere_InOutro_InHuey;
    [SerializeField] private Transform Shrap_SpawnsHere_InOutro_InHuey;
    [SerializeField] private Transform Outro_Huey_SpawnsHere;
    [SerializeField] private Transform Outro_Huey_LandsHere;

    public NavMeshAgent DoomedPrisNMA;

    [Header("Liberated Prisoner Settings")]
    [SerializeField] private float LiberatedPrisonerNMASpeed;
    [SerializeField] private float LiberatedShrapNMASpeed;
    [SerializeField] private AnimatorController LiberatedPrisonerAnimController;

    public override void Start_Cutscene(int sceneID) {
        MiniMap.SetActive(false);
        sargeInteractor.CutsceneController = this;
        sargeInteractor.CutsceneID = sceneID;
        _gc.SetActive_CinematicMode(true);
        if (sceneID == 1) {
            StartCoroutine(Control_Intro());
        }
        if (sceneID == 3) {
            foreach (var sfx in buzzingSFXs) {
                sfx.enabled = false;
            }
            StartCoroutine(Control_InfilScene());
        }
        if (sceneID == 4) {
            StartCoroutine(Control_SpiderScene());
        }
        if (sceneID == 5) {
            StartCoroutine(Control_RescueScene());
        }
        if (sceneID == 6) {
            StartCoroutine(Control_Outro());
        }
    }

    private string infilStr1, infilStr2, infilStr3;
    private string spiderStr1, spiderStr2;
	private string rescueStr1, rescueStr2, rescueStr3, rescueStr4, rescueStr5, rescueStr6, rescueStr7;
    private string outroStr1, outroStr2;

    private Func<AIHealth, AIHealth, AIHealth, AIHealth, AIHealth, AIHealth, AIHealth, bool> isShrapStillGuarded =
        (guard1, guard2, guard3, guard4, guard5, guard6, guard7) => {
            if  ((guard1 != null && guard1.CurrHealth > 0) ||
                (guard2 != null && guard2.CurrHealth > 0) ||
                (guard3 != null && guard3.CurrHealth > 0) ||
                (guard4 != null && guard4.CurrHealth > 0) ||
                (guard5 != null && guard5.CurrHealth > 0) ||
                (guard6 != null && guard6.CurrHealth > 0) ||
                (guard7 != null && guard7.CurrHealth > 0))
                return true;
            return false;
        };
    private GameObject shrapLiberatedClone = null, rescueSceneShrap = null, spiderOMaticLiberatedPrisoner1Clone = null, spiderOMaticLiberatedPrisoner2Clone = null, spiderOMaticLiberatedPrisoner3Clone = null;
    private Action<GameObject> setGameObjectInvisible = (obj) => {
        obj.DoAction_Recursively_OnSelf_AndChildeObjects((obj) => {
            if (obj.TryGetComponent<Renderer>(out Renderer r))
                r.enabled = false;
        });
    };
    private void GetLiberatedCharacterReadyForGameplay(GameObject obj){
        bool isShrap = string.Compare(obj.name, liberatedShrapName, StringComparison.OrdinalIgnoreCase) == 0;
        obj.DoAction_Recursively_OnSelf_AndChildeObjects((obj) => {
            if (obj.TryGetComponent<Renderer>(out Renderer r))
                r.enabled = true;
        });
        if (obj.TryGetComponent<Animator>(out Animator anim)) {
            anim.runtimeAnimatorController = LiberatedPrisonerAnimController;
        }
        if (obj.TryGetComponent<NavMeshAgent>(out NavMeshAgent nma)) {
            nma.enabled = true;
            nma.speed = isShrap ? LiberatedShrapNMASpeed : LiberatedPrisonerNMASpeed;
            if (isShrap) nma.obstacleAvoidanceType = ObstacleAvoidanceType.HighQualityObstacleAvoidance;
        }

        if (isShrap) { // Only Shrap should be following sarge.
            if (obj.TryGetComponent<FollowSarge>(out FollowSarge fs)) {
                fs.enabled = true;
                fs.StartOrStop_FollowingSarge(startingToFollow: true);
            }
        }
        else {
            nma.SetDestination(LiberatedSpiderOMaticPrisonersDespawnHere.position);
            anim.SetFloat(_animIDMotionSpeed, 6f);
            StartCoroutine(DespawnWhenClose(obj, LiberatedSpiderOMaticPrisonersDespawnHere.position));
        }
    }

    private IEnumerator DespawnWhenClose(GameObject obj, Vector3 endPos) {
        yield return new WaitUntil(() => Vector3.Distance(obj.transform.position, endPos) < 3f);
        Destroy(obj);
    }

    public CameraSequence CamSeq { get; set; }
    public GlobalControl globalControl { get => _gc; set => _gc = value; }


    // Start is called before the first frame update
    void Start() {
        Objectives = new List<string>(){
            "",
            "Reach the bridge",
            "Shut off the electric fence",
            $"Rescue <color={_gc.playerHtml}>Shrap</color>",
            $"Escort <color={_gc.playerHtml}>Shrap</color> to the helipad"
        };

        CheckpointCheck();
        if (loadedFromCheckpoint && GlobalControl.NumCheckpointsReached > 2)
            DisableTheZappers();

        Shrap.TryGetComponent_LogErrorOtherwise<NavMeshAgent>(out shrapNMA, $"Shrap: I need a NavMeshAgent!");
        _animIDSargeCinematicFreeFall = Animator.StringToHash("Lvl8_FreeFall");
        _animIDSargeCinematicOnRadio = Animator.StringToHash("Lvl8_OnRadio");
        _animIDStandToProne = Animator.StringToHash("StandToProne"); 
        _animIDMotionSpeed = Animator.StringToHash("MotionSpeed");
        _animIDMoving = Animator.StringToHash("Moving");
        _animIDPeekingRoundCorner = Animator.StringToHash("Lvl8_SpiderScene");
        SetTexture_AccordingToGivenFaction(beanieMat, beanieTexes, FactionHelper.Global_PlayerFactionSelection);

        infilStr1 = $"This is <color={_gc.playerHtml}>Bravo Leader</color> to <color={_gc.playerHtml}>Sly Fox</color>. " +
            $"Objective one accomplished.";
        infilStr2 = $"Roger that. Proceed with the rescue objective. Free any captured <color={_gc.prisHtml}>{_gc.prisCol}</color> " +
            $"prisoners that you encounter.";
        infilStr3 = $"We'll have a helicopter pick you up inside the POW compound after you rescue <color={_gc.playerHtml}>Shrap</color>. " +
            "Good luck.";

        spiderStr1 = "Turning men into spiders? That madman has gone too far! I hate spiders!";
        spiderStr2 = $"How many <color={_gc.enemyHtml}>{_gc.enemyCol}</color> guards did I see in there? Seven, right? I gotta take them out " +
            $"before <color={_gc.playerHtml}>Shrap</color> gets transformed.";

        rescueStr1 = $"<color={_gc.playerHtml}>Sarge</color>, dude, I'm so glad to see you!";
        rescueStr2 = $"Good to see you, too, <color={_gc.playerHtml}>Shrap</color>. And stop calling me 'dude'!";
        rescueStr3 = $"You got it, <color={_gc.playerHtml}>Sarge</color>.";
        rescueStr4 = "We gotta get outta here, fast. Grab a weapon and follow me.";
        rescueStr5 = $"I don't think I'd be safe with a weapon, <color={_gc.playerHtml}>Sarge</color>. I'm feeling kinda hazy.";
        rescueStr6 = "They gave us some kind of serum a few hours ago. Must have been to help this machine transform us into spiders.";
        rescueStr7 = $"You'll get some medical attention at the <color={_gc.playerHtml}>{_gc.playerCol}</color> base. But we gotta go right now!";

        outroStr1 = $"<color={_gc.playerHtml}>Sarge</color>, man, everyone looks like ants from up here.";
        outroStr2 = "I was thinking the same thing.";

        List<CameraShot> l = new() {
            introShot1,
            infilShot1, infilShot2, infilShot3,
            spiderShot1, spiderShot2, spiderShot3, spiderShot4, spiderShot5, spiderShot6,
            rescueShot1 , rescueShot2, rescueShot3, rescueShot4, rescueShot5, rescueShot6,
            outroShot1, outroShot2, outroShot3
        };
        CamSeq = new CameraSequence(l);

        if (!loadedFromCheckpoint)
            Start_Cutscene(sceneID: 1);
        else
            starterAssetsInputs.IsInPlayerActionMap = true;
    }

    // Update is called once per frame
    void Update()
    {
    }

    private IEnumerator Control_Intro() {
        SetVisible_GameplaySarge(isSettingVisible: false);
        var tempHuey = GameObject.Instantiate(Huey_DropsOff_Sarge,
            HueyLandsHere_WhenSargeIsDroppedOff.position,
            HueyLandsHere_WhenSargeIsDroppedOff.rotation);
        cutsceneSpawns.Add(tempHuey);
        StartCoroutine(Lerp_HueySound(tempHuey, 5f, 0f, 1f));

        StartCoroutine(Cinematic_CamControl(0, 0, CamSeq));
        yield return new WaitForSeconds(introShot1.time);
        End_Cutscene(sceneID: 1);
    }

    private IEnumerator Control_InfilScene() {
        foreach (var annoyingCollider in collidersThatGetInTheWayDuringInfilScene) {
            annoyingCollider.enabled = false;
        }
        StartCoroutine(Cinematic_CamControl(1, 3, CamSeq));
        Sarge.GetComponent<ThirdPersonController>().ResetAllMovement();// no need to do a TryGet check here. Game is unplayable without TPC.
        SetVisible_GameplaySarge(isSettingVisible: false);
        Sarge.TryGetComponent_HardCodedErrorMsg<Visible>(out Visible v);
        v.SetCharacterVisible(isSettingVisible: false);

        var infilSarge = GameObject.Instantiate(sargeCinematicScript.gameObject, CinSarge_SpawnsHere_InInfilScene.position, CinSarge_SpawnsHere_InInfilScene.rotation);
        var grav = infilSarge.AddComponent<CharControllerGravity>();
        grav.Grounded = false;
        grav.GroundLayers = 1 << 6;
        grav.Gravity = -.05f;
        grav.GroundedRadius = .1f;
        grav.GroundedOffset = -.02f;
        infilSarge.name = "Sarge_InfiltrationScene";
        infilSarge.TryGetComponent_LogErrorOtherwise<Animator>(out Animator infilSargeAnim, $"{infilSarge.name}: My copy needs an Animator script!");
        infilSargeAnim.SetFloat(_animIDMotionSpeed, 0f);//prevent footstep sounds
        infilSargeAnim.SetBool(_animIDSargeCinematicFreeFall, true);
        infilSarge.TryGetComponent_LogErrorOtherwise<CharacterController>(out CharacterController cc, $"{infilSarge.name}: My copy needs a CharacterController!");
        cc.enabled = true;
        cutsceneSpawns.Add(infilSarge);

        StartCoroutine(CountTimeWhileSargeFalls(grav));

        yield return new WaitUntil(() => grav.Grounded);
        string[] infilSceneCards = new string[] { infilStr1, infilStr2, infilStr3 };
        float[] infilSceneTimes = new float[] { infilShot1.time - _timeSargeTookToJump, infilShot2.time, infilShot3.time };
        Run_Dialogue(infilSceneCards, infilSceneTimes, FactionHelper.Global_PlayerFactionSelection);
        if (infilSarge.TryGetComponent<RadioPackActions>(out RadioPackActions rpa))
            rpa.SetActive_PackAndReceiver(true);
        infilSargeAnim.SetBool(_animIDSargeCinematicFreeFall, false);
        infilSargeAnim.SetBool(_animIDSargeCinematicOnRadio, true);

        yield return new WaitForSeconds(infilShot1.time + infilShot2.time + infilShot3.time);
        End_Cutscene(sceneID: 3);
    }

    private IEnumerator CountTimeWhileSargeFalls(CharControllerGravity grav) {
        while (!grav.Grounded) {
            _timeSargeTookToJump += Time.deltaTime;
            yield return null;
        }
    }

    private IEnumerator CountTimeWhileSargePeeks(AnimatorStateInfo info) {
        while (!info.IsName("Idle-Walk-RifleCustomized")) {
            _timeSargeTookToPeek += Time.deltaTime;
            yield return null;
        }
    }

    public void SetFenceObjective() {
        globalControl.Set_CurrObjective_Location(SurgeSuppressorObjectivePos.position);
    }

    public void SetShrapObjective() {
        globalControl.Set_CurrObjective_Location(ShrapObjectivePos.position);
    }

    /// <summary>
    /// Single-purpose method for removing every prisoner that Sarge can reach before the SpiderOMatic scene.
    /// </summary>
    public void DespawnPrisonersBeforeSpiderOMatic() {
        foreach (GameObject g in PrisonersBeforeSpiderOMatic) {
            if (g != null) {
                Destroy(g);
            }
        }
    }

    private IEnumerator Control_SpiderScene() {
        audioHandler.Start_OrStop_Moozik(isStarting: false, 0f);
        PlayMuzik_IfAvailable(moozikID: 1);
        spiderNMAs = new();
        SpawnSpider();
        var rb = Shrap.AddComponent<Rigidbody>();
        rb.useGravity = false;

        shrapNMA.enabled = Prisoner_CutsceneNMA.enabled = Prisoner_CutsceneNMA2.enabled = Prisoner_CutsceneNMA3.enabled = true;
        shrapNMA.SetDestination(Prisoners_MarchHere_ThenStop.position);
        Prisoner_CutsceneNMA.SetDestination(Prisoners_MarchHere_ThenStop.position);
        Prisoner_CutsceneNMA2.SetDestination(Prisoners_MarchHere_ThenStop.position);
        Prisoner_CutsceneNMA3.SetDestination(Prisoners_MarchHere_ThenStop.position);
        Start_OrStop_Prisoners(isStarting: true);
        GameObject shrapCamStartPos = new();
        GameObject shrapCamEndPos = new();
        GameObject shrapCamFocusObj = new();
        shrapCamStartPos.transform.parent = Shrap.transform;
        shrapCamEndPos.transform.parent = Shrap.transform;
        shrapCamFocusObj.transform.parent = Shrap.transform;
        shrapCamStartPos.transform.localPosition = Vector3.up * 1.5f + Vector3.right * 3f + Vector3.forward * 3f;
        shrapCamEndPos.transform.localPosition = Vector3.up * 1.5f + Vector3.right * 3f + Vector3.forward * 2f;
        shrapCamFocusObj.transform.localPosition = Vector3.up * 1.5f;
        spiderShot5.startPos = shrapCamStartPos.transform;
        spiderShot5.endPos = shrapCamEndPos.transform;
        spiderShot5.focusObj = shrapCamFocusObj;

        Area7_Door1SFX.Play();
        SpiderOMaticDoor1.transform.localPosition = SpiderOMaticDoor1OpenPos.localPosition;
        SpiderOMaticDoor2.transform.localPosition = SpiderOMaticDoor2OpenPos.localPosition;

        StartCoroutine(Cinematic_CamControl(4, 9, CamSeq));

        Sarge.GetComponent<ThirdPersonController>().ResetAllMovement();// no need to do a TryGet check here. Game is unplayable without TPC.
        SetVisible_GameplaySarge(isSettingVisible: false);
        var spiderSceneSarge = GameObject.Instantiate(sargeCinematicScript.gameObject, SargeStandsHere_PeekingAtSpiderOMatic.position, SargeStandsHere_PeekingAtSpiderOMatic.rotation);
        spiderSceneSarge.TryGetComponent_HardCodedErrorMsg<Animator>(out Animator sscAnim);
        sscAnim.SetBool(_animIDPeekingRoundCorner, true);
        cutsceneSpawns.Add(spiderSceneSarge);

        StartCoroutine(CountTimeWhileSargePeeks(sscAnim.GetCurrentAnimatorStateInfo(0)));
        yield return new WaitUntil(() => sscAnim.GetCurrentAnimatorStateInfo(0).IsName("Idle-Walk-RifleCustomized"));

        yield return new WaitForSeconds((spiderShot1.time - _timeSargeTookToPeek) + spiderShot2.time + spiderShot3.time);
        sscAnim.SetBool(_animIDPeekingRoundCorner, false);
        string[] spiderSceneCardsA = new string[] { spiderStr1 };
        float[] spiderSceneTimesA = new float[] { spiderShot4.time };
        Run_Dialogue(spiderSceneCardsA, spiderSceneTimesA, FactionHelper.Global_PlayerFactionSelection);

        yield return new WaitForSeconds(spiderShot4.time + spiderShot5.time);
        string[] spiderSceneCardsB = new string[] { spiderStr2 };
        float[] spiderSceneTimesB = new float[] { spiderShot6.time };
        Run_Dialogue(spiderSceneCardsB, spiderSceneTimesB, FactionHelper.Global_PlayerFactionSelection);
        yield return new WaitForSeconds(spiderShot6.time);

        End_Cutscene(sceneID: 4);
    }

    private IEnumerator ReadySpiders_ForGameplay() {
        int itr = -1;
        foreach (NavMeshAgent nma in spiderNMAs) {
            var obj = nma.gameObject;
            obj.TryGetComponent_HardCodedErrorMsg<RotateOnRamps>(out RotateOnRamps ror);
            Destroy(ror);
            nma.enabled = false;
            yield return null;
            yield return nma.transform.Lerp_Transform_ToAnotherSpot(SpidersDests[++itr].position, .05f);
            obj.TryGetComponent_HardCodedErrorMsg<Bug_Controller>(out Bug_Controller bc);
            bc.enabled = true;
            bc.viewRadius = 0f;
        }
    }

    public void Start_OrStop_Prisoners(bool isStarting) {
        if (Shrap != null) Shrap.TryGetComponent_LogErrorOtherwise<NavMeshAgent>(out shrapNMA, $"{Shrap.name}: I need a NavMeshAgent!");

        if (shrapNMA != null) shrapNMA.isStopped = !isStarting;
        if (Prisoner_CutsceneNMA != null) Prisoner_CutsceneNMA.isStopped = !isStarting;
        if (Prisoner_CutsceneNMA2 != null) Prisoner_CutsceneNMA2.isStopped = !isStarting;
        if (Prisoner_CutsceneNMA3 != null) Prisoner_CutsceneNMA3.isStopped = !isStarting;
        //Debug.Log($"Lvl8Ctl Diags: isStopped is being set to {!isStarting}");
    }

    public void SpawnSpider() {
        if (spiderCnt == 4) {
            Debug.LogError("Lvl8Ctl: Should not have spawned more than 4 spiders!");
            return;
        }
        var spider = GameObject.Instantiate(Spider_Example, SpidersSpawnHere.position, SpidersSpawnHere.rotation);
        spider.name = "SpiderThatWasAPrisoner";

        spider.AddComponent<RotateOnRamps>();

        spider.TryGetComponent_LogErrorOtherwise<Animator>(out Animator anim, $"{spider.name}: I need an Animator!");
        anim.SetBool(_animIDMoving, true);

        var spiderNMA = spider.AddComponent<NavMeshAgent>();
        spiderNMAs.Add( spiderNMA );
        spiderNMA.enabled = true;
        spiderNMA.updateRotation = false;
        spiderNMA.SetDestination(SpidersDests[spiderCnt++].position);
        spiderNMA.obstacleAvoidanceType = ObstacleAvoidanceType.NoObstacleAvoidance;
        spiderNMA.speed = Spider_Speed;
    }

    public void SendPrisoner_ToHisDeath() {
        if (DoomedPrisNMA != null) {
            //Debug.Log($"Lvl8Ctl Diags: Sending the prisoner at the top of the ramp to his death.");
            DoomedPrisNMA.isStopped = false;
            DoomedPrisNMA.gameObject.TryGetComponent_LogErrorOtherwise<Animator>(out Animator anim, $"{DoomedPrisNMA.gameObject.name}: I need an " +
    "Animator component!");
            anim.SetTrigger(_animIDStandToProne);
            DoomedPrisNMA.gameObject.TryGetComponent_LogErrorOtherwise<CapsuleCollider>(out CapsuleCollider cc, $"{DoomedPrisNMA.gameObject.name}: I " +
    "need a Capsule Collider!");
            cc.center = Prisoner_CapsuleCentre_WhenEnteringSpiderOMatic;
            cc.height = Prisoner_CapsuleHeight_WhenEnteringSpiderOMatic;
            // still need to adjust his speed
            DoomedPrisNMA.SetDestination(Prisoners_CrawlHere_ToBecomeSpiders.position);
        }
    }

    private IEnumerator WaitForShrapsGuards_ToDie() {
        while (isShrapStillGuarded(Guard1, Guard2, Guard3, Guard4, Guard5, Guard6, Guard7)) {
            yield return null;
        }
        Start_Cutscene(sceneID: 5);
    }

    private IEnumerator SetLiberateShrapClonesHealth() {
        yield return null;// wait for AIHealth to set his health based on GlobalControl's defaults.
        shrapLiberatedClone.TryGetComponent_HardCodedErrorMsg<AIHealth>(out AIHealth slch);
        slch.MaxHealth = 100f;
        slch.CurrHealth = 100f;
    }

    private void StopDoorsFromReclosingOnTheWayOut() {
        foreach (DoorOpenerSwitch dos in DoorOpenerSwitches) {
            dos.SelfClosesAfterDelay = false;
        }
    }

    private IEnumerator Control_RescueScene() {
        audioHandler.Start_OrStop_Moozik(isStarting: false, 0f);
        PlayMuzik_IfAvailable(moozikID: 2);
        SetVisible_GameplaySarge(isSettingVisible: false);

        var rescueSceneSarge = GameObject.Instantiate(sargeCinematicScript.gameObject, Sarge_StandsHere_DuringRescueScene.position, Sarge_StandsHere_DuringRescueScene.rotation);
        rescueSceneSarge.name = "Rescue Scene Sarge";
        cutsceneSpawns.Add(rescueSceneSarge);

        rescueSceneShrap = GameObject.Instantiate(Shrap_Cutscenes, Shrap_StandsHere_DuringRescueScene.position, Shrap_StandsHere_DuringRescueScene.rotation);
        rescueSceneSarge.TryGetComponent_HardCodedErrorMsg<SoldierFaction>(out SoldierFaction sf);
        sf.Set_Mat();
        rescueSceneShrap.name = "Rescue Scene Shrap";
        rescueSceneShrap.TryGetComponent_HardCodedErrorMsg<Animator>(out Animator rssAnim);
        rssAnim.enabled = true;//no clue why, but his Animator is disabled when he spawns.
        cutsceneSpawns.Add(rescueSceneShrap);

        //do not add to cutscene spawns, as that means they're intended for deletion
        shrapLiberatedClone = GameObject.Instantiate(Shrap, Shrap_StartsHere_AfterRescueScene.position, Shrap_StartsHere_AfterRescueScene.rotation);
        shrapLiberatedClone.name = liberatedShrapName;
        setGameObjectInvisible(shrapLiberatedClone);

        Set_Visibility_OfSelf_AndChildeObjects(Shrap, amIBecomingVisible: false);
        Shrap.TryGetComponent_HardCodedErrorMsg<MissionFailsOnDespawn>(out MissionFailsOnDespawn mfod);
        mfod.Set_DestroyedByScript();

        if (Prisoner_CutsceneNMA != null) {
            spiderOMaticLiberatedPrisoner1Clone = GameObject.Instantiate(Prisoner_CutsceneNMA.gameObject, Prisoner1_LiberatedStartSpot.position, Prisoner1_LiberatedStartSpot.rotation);
            spiderOMaticLiberatedPrisoner1Clone.name = "spiderOMaticLiberatedPrisoner1";
            setGameObjectInvisible(spiderOMaticLiberatedPrisoner1Clone);
            Destroy(Prisoner_CutsceneNMA.gameObject);
        }
        if (Prisoner_CutsceneNMA2 != null) {
            spiderOMaticLiberatedPrisoner2Clone = GameObject.Instantiate(Prisoner_CutsceneNMA2.gameObject, Prisoner2_LiberatedStartSpot.position, Prisoner2_LiberatedStartSpot.rotation);
            spiderOMaticLiberatedPrisoner2Clone.name = "spiderOMaticLiberatedPrisoner2";
            setGameObjectInvisible(spiderOMaticLiberatedPrisoner2Clone);
            Destroy(Prisoner_CutsceneNMA2.gameObject);
        }
        if (Prisoner_CutsceneNMA3 != null) {
            spiderOMaticLiberatedPrisoner3Clone = GameObject.Instantiate(Prisoner_CutsceneNMA3.gameObject, Prisoner3_LiberatedStartSpot.position, Prisoner3_LiberatedStartSpot.rotation);
            spiderOMaticLiberatedPrisoner3Clone.name = "spiderOMaticLiberatedPrisoner3";
            setGameObjectInvisible(spiderOMaticLiberatedPrisoner3Clone);
            Destroy(Prisoner_CutsceneNMA3.gameObject);
        }

        StartCoroutine(Cinematic_CamControl(10, 15, CamSeq));
        string[] rescueSceneCards = new string[] { rescueStr1, rescueStr2, rescueStr3, rescueStr4, rescueStr5, rescueStr6, rescueStr7 };
        float[] rescueSceneTimes = new float[] { rescueShot1.time, rescueShot2.time, rescueShot3.time, rescueShot4.time,
            5f, 7f, rescueShot6.time };
        Run_Dialogue(rescueSceneCards, rescueSceneTimes, FactionHelper.Global_PlayerFactionSelection);

        yield return new WaitForSeconds(rescueShot1.time + rescueShot2.time + rescueShot3.time + rescueShot4.time +
            rescueShot5.time + rescueShot6.time);
        End_Cutscene(sceneID: 5);
    }

    private void EnableWayBackSpawners() {
        foreach (GameObject obj in wayBackSpawners) {
            foreach (var ss in obj.GetComponents<SoldierSpawner>()) {
                ss.ObjectiveCompleted = true;
            }
        }
    }

    /// <summary>
    /// Called from an Invoke() method in a different script.
    /// </summary>
    private void EnableOutroTrigger() {
        EndLvlTrggr.enabled = true;
    }

    private IEnumerator Control_Outro() {
        shrapLiberatedClone.TryGetComponent_HardCodedErrorMsg<MissionFailsOnDespawn>(out MissionFailsOnDespawn mfod);
        mfod.Set_DestroyedByScript();
        yield return null;// give the script time to adjust
        Sarge.GetComponent<ThirdPersonController>().ResetAllMovement();
        SetVisible_GameplaySarge(isSettingVisible: false);
        audioHandler.Start_OrStop_Moozik(isStarting: false, 0f);
        PlayMuzik_IfAvailable(moozikID: 3);

        var outroSargeA = GameObject.Instantiate(sargeCinematicScript.gameObject, CinSarge_StartsHere_InOutro.position, CinSarge_StartsHere_InOutro.rotation);
        outroSargeA.name = "outroSargeA";
        var outroShrapA = GameObject.Instantiate(Shrap_Cutscenes, Shrap_StartsHere_InOutro.position, Shrap_StartsHere_InOutro.rotation);
        outroShrapA.name = "outroShrapA";
        cutsceneSpawns.Add(outroSargeA);
        cutsceneSpawns.Add(outroShrapA);

        outroSargeA.TryGetComponent_HardCodedErrorMsg<Animator>(out Animator outroSargeAAnim);
        outroShrapA.TryGetComponent_HardCodedErrorMsg<Animator>(out Animator outroShrapAAnim);

        outroSargeAAnim.SetFloat(_animIDMotionSpeed, 1.8f);
        StartCoroutine(SetFloatToZero_WhenPointReached(outroSargeAAnim, CinSarge_WalksHere_InOutro, minDistance: .05f, _animIDMotionSpeed));
        outroShrapAAnim.SetFloat(_animIDMotionSpeed, 1.8f);
        StartCoroutine(SetFloatToZero_WhenPointReached(outroShrapAAnim, Shrap_WalksHere_InOutro, minDistance: .05f, _animIDMotionSpeed));
        StartCoroutine(Lerp_Obj_PosAndRot(outroSargeA.transform, CinSarge_StartsHere_InOutro, CinSarge_WalksHere_InOutro, outroShot1.time));
        StartCoroutine(Lerp_Obj_PosAndRot(outroShrapA.transform, Shrap_StartsHere_InOutro, Shrap_WalksHere_InOutro, outroShot1.time));

        var outroHuey = GameObject.Instantiate(Outro_Huey_SpawnTemplate, Outro_Huey_SpawnsHere.position, Outro_Huey_SpawnsHere.rotation);
        outroHuey.name = "outroHuey";
        cutsceneSpawns.Add(outroHuey);

        StartCoroutine(Cinematic_CamControl(16, 18, CamSeq));
        outroHuey.TryGetComponent_HardCodedErrorMsg<AudioSource>(out AudioSource aSrc);
        aSrc.enabled = true;
        StartCoroutine(Lerp_HueySound(outroHuey, 2f, 0f, 1f));
        yield return Lerp_Obj_PosAndRot(outroHuey.transform, Outro_Huey_SpawnsHere, Outro_Huey_LandsHere, outroShot1.time);
        simulatedHueySFX.Play();
        string[] outroCards = new string[] { outroStr1, outroStr2 };
        float[] outroTimes = new float[] { outroShot2.time, outroShot3.time };
        Run_Dialogue(outroCards, outroTimes, FactionHelper.Global_PlayerFactionSelection);

        var outroSargeB = GameObject.Instantiate(sargeCinematicScript.gameObject, CinSarge_SpawnsHere_InOutro_InHuey.position, CinSarge_SpawnsHere_InOutro_InHuey.rotation);
        outroSargeB.name = "outroSargeB";
        var outroShrapB = GameObject.Instantiate(Shrap_Cutscenes, Shrap_SpawnsHere_InOutro_InHuey.position, Shrap_SpawnsHere_InOutro_InHuey.rotation);
        outroShrapB.name = "outroShrapB";
        cutsceneSpawns.Add(outroSargeB);
        cutsceneSpawns.Add(outroShrapB);

        yield return new WaitForSeconds(outroShot2.time + outroShot3.time);

        End_Cutscene(sceneID: 6);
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
        globalControl.Start_OrStop_Moozik(sceneID == 1);
        starterAssetsInputs.IsInPlayerActionMap = true;
        globalControl.Toggle_ObjectiveUpdateMenu(true);

        if (sceneID == 1) {// intro being wrapped up
            globalControl.Set_CurrObjective_Name(Objectives[sceneID - 1], Objectives[sceneID]);
            SetVisible_GameplaySarge(isSettingVisible: true);
            globalControl.Set_CurrObjective_Location(BridgeObjectivePos.position);
        }
        else if (sceneID == 3) {// infil scene is finishing up
            globalControl.Set_CurrObjective_Name(Objectives[sceneID - 1], Objectives[sceneID]);
            foreach (var annoyingCollider in collidersThatGetInTheWayDuringInfilScene) {
                annoyingCollider.enabled = true;
            }
            StartCoroutine(this.Invisibly_Lerp_Transform_ToAnother_Spot_WithOptionalAction(Sarge_MoveHere_AfterInfilScene.position, Sarge.transform, 0.05f, doIReappear: true,
                (obj, booleanEndOfLerp) => {
                    obj.TryGetComponent_LogErrorOtherwise<PlayerInput>(out PlayerInput input, "Sarge needs a PlayerInput component!");
                    obj.TryGetComponent_HardCodedErrorMsg<Visible>(out Visible v);
                    if (booleanEndOfLerp) {
                        input.DeactivateInput();
                    }
                    else {
                        v.SetCharacterVisible(true);
                        input.ActivateInput();
                    }
                }
            ));

            audioHandler.Change_MoozikClip(prisonCompoundClip);
            audioHandler.Start_OrStop_Moozik(isStarting: true, delayBetweenReplays: 45f);
        }
        else if (sceneID == 4) {
            globalControl.Set_CurrObjective_Name(Objectives[sceneID - 2], Objectives[sceneID - 1]);
            StartCoroutine(WaitForShrapsGuards_ToDie());
            SetVisible_GameplaySarge(isSettingVisible: true);
        }
        else if (sceneID == 5) {// these guys, if they survived, should be following Sarge.
            GetLiberatedCharacterReadyForGameplay(shrapLiberatedClone);
            EnableWayBackSpawners();
            helipadSecureChecker.ObjectiveCompleted = true;
            StartCoroutine(SetLiberateShrapClonesHealth());
            if (spiderOMaticLiberatedPrisoner1Clone != null) GetLiberatedCharacterReadyForGameplay(spiderOMaticLiberatedPrisoner1Clone);
            if (spiderOMaticLiberatedPrisoner2Clone != null) GetLiberatedCharacterReadyForGameplay(spiderOMaticLiberatedPrisoner2Clone);
            if (spiderOMaticLiberatedPrisoner3Clone != null) GetLiberatedCharacterReadyForGameplay(spiderOMaticLiberatedPrisoner3Clone);
            StartCoroutine(ReadySpiders_ForGameplay());

            StartCoroutine(this.Invisibly_Lerp_Transform_ToAnother_Spot_WithOptionalAction(Sarge_StartsHere_AfterRescueScene.position, Sarge.transform, 0.05f, doIReappear: true,
                (obj, b) => {
                    obj.TryGetComponent_LogErrorOtherwise<PlayerInput>(out PlayerInput input, "Sarge needs a PlayerInput component!");
                    if (b)
                        input.DeactivateInput();
                    else
                        input.ActivateInput();
                }
            ));

            StopDoorsFromReclosingOnTheWayOut();// prevents doors from closing onto Shrap, as this causes his NMA to act strangely.

            globalControl.Set_CurrObjective_Name(Objectives[sceneID - 2], Objectives[sceneID - 1]);
            globalControl.Set_CurrObjective_Location(HelipadObjectivePos.position);

            audioHandler.Change_MoozikClip(moveOutClip);
            audioHandler.Start_OrStop_Moozik(isStarting: true, delayBetweenReplays: 45f);
        }
        else if (sceneID == 6) {

            _gc.EndMission(didSargeSucceed: true, lvlPlayed: 8);
        }
        audioHandler.Start_OrStop_Moozik(isStarting: true, 60f);
        MiniMap.SetActive(true);
        Reset_Sarge_OnMiniMap();
    }
}
