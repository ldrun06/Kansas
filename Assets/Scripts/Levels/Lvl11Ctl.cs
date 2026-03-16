using StarterAssets;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Lvl11Ctl : LevelController, IStartCutscene {

    public CameraSequence CamSeq { get; set; }
    public GlobalControl globalControl { get => _gc; set => _gc = value; }

    public override void Start_Cutscene(int sceneID) {
        MiniMap.SetActive(false);
        sargeInteractor.CutsceneController = this;
        sargeInteractor.CutsceneID = sceneID;
        _gc.SetActive_CinematicMode(true);

        if (sceneID == 1) {
            StartCoroutine(ControlIntro());
        }
        else if (sceneID == 2) {
            StartCoroutine(FrontGate.Open_OrClose_Door(isOpening: true));
            StartCoroutine(ControlAssaultScene());
        }
    }

    private string introStr1, introStr2, introStr3, introStr4, introStr5, introStr6, introStr7, introStr8;
    private string assaultStr1, assaultStr2, assaultStr3, assaultStr4, assaultStr5, assaultStr6, assaultStr7;

    [SerializeField] private Material VikkisPortraitMat;
    [SerializeField] private Texture[] VikkisPortraitTexes;
    [SerializeField] private Renderer[] FlagRenderers;
    [SerializeField] private Texture[] FlagTexes;

    [SerializeField] private Transform surgeSuppressorObjPos;
    [SerializeField] private Transform frontGateObjPos;
    [SerializeField] private Transform portalObjPos;
    [SerializeField] private Renderer GrimmsBoat;
    [SerializeField] private AudioSource coastalSFX;
    [SerializeField] private GameObject GrimmAssaultScene;
    [SerializeField] private Transform SargeSpawnsHereInAssaultScene;
    [SerializeField] private string PathToSargesRadioPack;
    [SerializeField] private string PathToSargesRadioReceiver;
    [SerializeField] private GameObject GrimmsGuard1;
    [SerializeField] private GameObject GrimmsGuard2;
    [SerializeField] private GameObject RobotExample;
    [SerializeField] private Transform ExplSFXComesFromHere;
    [SerializeField] private Transform Robot1SpawnsHereInAssaultScene;
    [SerializeField] private Transform Robot2SpawnsHereInAssaultScene;
    [SerializeField] private Transform Robot3SpawnsHereInAssaultScene;
    [SerializeField] private Transform Robot1MovesHereInAssaultScene;
    [SerializeField] private Transform Robot2MovesHereInAssaultScene;
    [SerializeField] private Door FrontGate;
    [SerializeField] private Collider EndLvlTrigger;

    [SerializeField] private CameraShot introShot1;
    [SerializeField] private CameraShot introShot2;
    [SerializeField] private CameraShot introShot3;
    [SerializeField] private CameraShot introShot4;
    [SerializeField] private CameraShot introShot5;
    [SerializeField] private CameraShot introShot6;
    [SerializeField] private CameraShot introShot7;
    [SerializeField] private CameraShot introShot8;

    [SerializeField] private CameraShot assaultShot1;
    [SerializeField] private CameraShot assaultShot2;
    [SerializeField] private CameraShot assaultShot3;
    [SerializeField] private CameraShot assaultShot4;
    [SerializeField] private CameraShot assaultShot5;
    [SerializeField] private CameraShot assaultShot6;
    [SerializeField] private CameraShot assaultShot7;

    // Start is called before the first frame update
    void Start() {
        Objectives = new List<string>(){
            "",
            "Shut down electric fence",
            "Open front gate",
            "Escape into Portal"
        };
        CheckpointCheck();

        introStr1 = $"Now that <color={_gc.playerHtml}>Bravo Company</color> has finally been reassembled, we can go after " +
            $"the remaining <color={_gc.spyHtml}>Portals</color>.";// grimm
        introStr2 = $"Because of that mission's high importance, I've temporarily placed " +
            $"<color={_gc.playerHtml}>Bravo Company</color> under the command of a more experienced sergeant.";// grimm
        introStr3 = $"So you'll be going alone on this one again. To <color={_gc.enemyHtml}>Fort Plastro</color>."; // grimm
        introStr4 = $"You know the place already, but intel reports that security has been beefed up since you last " +
            $"broke in."; // grimm
        introStr5 = $"<color={_gc.playerHtml}>Scorch</color> overheard the <color={_gc.enemyHtml}>{_gc.enemyCol}</color> " +
            $"discussing hundreds " +
            $"of troops being transferred out of the fort, so we believe that it's undermanned and therefore vulnerable."; // grimm
        introStr6 = $"<color={_gc.playerHtml}>Scorch</color> sure is a sneaky one, sir. But I guess it comes in handy."; // sarge
        introStr7 = $"Without a doubt, Sergeant. Your mission is to open the front gate from inside."; // grimm
        introStr8 = $"I'll be there with every man I can muster. If we can hold onto that fort, it will mean a symbolic " +
            $"victory for us."; // grimm

        assaultStr1 = $"<color={_gc.playerHtml}>Sly Fox</color>, this is Bravo- er..."; // sarge
        assaultStr2 = $"...former <color={_gc.playerHtml}>Bravo Leader</color>. Objective secured."; // sarge
        assaultStr3 = $"Our advance has been halted by these <color={_gc.enemyHtml}>giant robots</color> on the beach. " +
            $"My <color={_gc.playerHtml}>men</color> have been all but wiped out!"; // grimm
        assaultStr4 = $"Hang tight, <color={_gc.playerHtml}>Sly Fox</color>. The cavalry is on its way."; // sarge
        assaultStr5 = $"No, <color={_gc.playerHtml}>Sarge</color>. I'm ordering all the survivors here to retreat."; // grimm
        assaultStr6 = $"That goes for you, too. Get into the <color={_gc.spyHtml}>Portal</color>. It's your only chance."; // grimm
        assaultStr7 = $"Hurry, the <color={_gc.enemyHtml}>giant robots</color> have turned around and are closing on your position.";//grimm

        foreach (var ren in FlagRenderers) {
            SetTexture_AccordingToGivenFaction(ren.material, FlagTexes, FactionHelper.Global_EnemyFactionSelection);
        }
        SetTexture_AccordingToGivenFaction(VikkisPortraitMat, VikkisPortraitTexes, FactionHelper.Global_PlayerFactionSelection);

        // and in the sandbox mission, a reference will need to be made to Scorch playing around with the rockets.

        CamSeq = new CameraSequence(new List<CameraShot>() {
            introShot1 , introShot2 , introShot3 , introShot4 , introShot5 , introShot6 , introShot7 , introShot8,
            assaultShot1, assaultShot2, assaultShot3, assaultShot4, assaultShot5, assaultShot6, assaultShot7
        });

        if (!loadedFromCheckpoint)
            Start_Cutscene(sceneID: 1);
        else
            starterAssetsInputs.IsInPlayerActionMap = true;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private IEnumerator RunIntroDialogue() {
        yield return null;
        string[] introCards = {
            introStr1 , introStr2 , introStr3 , introStr4 , introStr5 , introStr6 , introStr7 , introStr8
        };
        float[] introTimes = {
            introShot1.time, introShot2.time, introShot3.time, introShot4.time, introShot5.time, introShot6.time, introShot7.time, introShot8.time
        };
        Run_Dialogue(introCards, introTimes, FactionHelper.Global_PlayerFactionSelection);
    }

    private IEnumerator ControlIntro() {
        audioHandler.Start_OrStop_Moozik(isStarting: false, 0f);
        PlayMuzik_IfAvailable(moozikID: 1);
        StartCoroutine(RunIntroDialogue());
        StartCoroutine(Cinematic_CamControl(0, 7, CamSeq));


        yield return new WaitForSeconds(introShot1.time + introShot2.time + introShot3.time + introShot4.time + introShot5.time +
            introShot6.time + introShot7.time + introShot8.time);
        End_Cutscene(sceneID: 1);
    }

    private IEnumerator RunAssaultSceneDialogue() {
        yield return null;
        string[] assaultCards = {
            assaultStr1, assaultStr2, assaultStr3, assaultStr4, assaultStr5, assaultStr6, assaultStr7
        };
        float[] assaultTimes = {
            assaultShot1.time, assaultShot2.time, assaultShot3.time, assaultShot4.time, assaultShot5.time, assaultShot6.time, assaultShot7.time
        };
        Run_Dialogue(assaultCards, assaultTimes, FactionHelper.Global_PlayerFactionSelection);
    }

    private IEnumerator ControlSargeInAssaultScene() {
        Sarge.GetComponent<ThirdPersonController>().ZeroAllInputs();
        SetVisible_GameplaySarge(isSettingVisible: false);
        Sarge.TryGetComponent_HardCodedErrorMsg<Visible>(out Visible v);
        v.SetCharacterVisible(isSettingVisible: false);
        var sargeAssaultScene = GameObject.Instantiate(sargeCinematicScript.gameObject, SargeSpawnsHereInAssaultScene.position,
            SargeSpawnsHereInAssaultScene.rotation);
        sargeAssaultScene.TryGetComponent_HardCodedErrorMsg<RadioPackActions>(out RadioPackActions rpa);
        yield return null; // give sargeAssaultScene time to go through the call to Start()
        rpa.SetActive_PackAndReceiver(isSettingActive: true);
        //var radioPack = sargeAssaultScene.transform.Find(PathToSargesRadioPack);
        //if (radioPack == null) Debug.LogError("Lvl11Ctl Diags: could not find the radiopack on Cinematic Sarge");
        //radioPack.gameObject.SetActive(true);
        //var radioReceiver = sargeAssaultScene.transform.Find(PathToSargesRadioReceiver);
        //if (radioReceiver == null) Debug.LogError("Lvl11Ctl Diags: could not find the radio receiver on Cinematic Sarge");
        //radioReceiver.gameObject.SetActive(true);
        cutsceneSpawns.Add(sargeAssaultScene);
        yield return null;
    }

    private IEnumerator ControlRobotsInAssaultScene() {
        // Usually we add these robots to the spawn templates, but not here. They're needed for gameplay.
        var robot1 = GameObject.Instantiate(RobotExample, Robot1SpawnsHereInAssaultScene.position, Robot1SpawnsHereInAssaultScene.rotation);
        var robot2 = GameObject.Instantiate(RobotExample, Robot2SpawnsHereInAssaultScene.position, Robot2SpawnsHereInAssaultScene.rotation);
        var robot3 = GameObject.Instantiate(RobotExample, Robot3SpawnsHereInAssaultScene.position, Robot3SpawnsHereInAssaultScene.rotation);
        yield return new WaitForSeconds(assaultShot1.time + assaultShot2.time + assaultShot3.time + assaultShot4.time + 
           .1f);// a little buffer time
        robot1.transform.Rotate(0f, 180f, 0f);
        robot2.transform.Rotate(0f, 180f, 0f);
        robot3.transform.Rotate(0f, 180f, 0f);
        yield return new WaitForSeconds(assaultShot5.time + assaultShot6.time - .5f);
        StartCoroutine(robot1.transform.Lerp_Transform_ToAnotherSpot(Robot1MovesHereInAssaultScene.position, assaultShot7.time));
        StartCoroutine(robot2.transform.Lerp_Transform_ToAnotherSpot(Robot2MovesHereInAssaultScene.position, assaultShot7.time));
    }

    private IEnumerator ControlWhistlingAndExplosionInAssaultScene() {
        GameObject iMakeExpl = new GameObject("assault scene expl");
        iMakeExpl.transform.SetPositionAndRotation(ExplSFXComesFromHere.position, Quaternion.identity);

        var shaker = iMakeExpl.AddComponent<CameraShakeReceiver>();
        shaker.camReceivingShake = globalControl.CinematicCamera;

        var explSFXComponent = iMakeExpl.AddComponent<AudioSource>();
        explSFXComponent.clip = cutsceneExplSFX;
        explSFXComponent.playOnAwake = false;
        cutsceneSpawns.Add(iMakeExpl);

        yield return new WaitForSeconds(assaultShot1.time + assaultShot2.time);
        explSFXComponent.Play();
        shaker.ShakeOwnedCamera(cutsceneCamShakeIntensity, cutsceneCamShakeTime);

        yield return new WaitForSeconds(assaultShot3.time + assaultShot4.time * 1.5f);
        // times 1.5 so expl doesn't always start at beginning of shot. Looks cheesy if you do that
        explSFXComponent.Play();
        shaker.ShakeOwnedCamera(cutsceneCamShakeIntensity, cutsceneCamShakeTime);
    }

    private IEnumerator ControlAssaultScene() {
        audioHandler.Start_OrStop_Moozik(isStarting: false, 0f);
        PlayMuzik_IfAvailable(moozikID: 2);
        StartCoroutine(RunAssaultSceneDialogue());
        StartCoroutine(Cinematic_CamControl(8, 14, CamSeq));

        GrimmsBoat.enabled = true;
        GrimmAssaultScene.SetActive(true);
        GrimmsGuard1.SetActive(true);
        GrimmsGuard2.SetActive(true);
        StartCoroutine(ControlRobotsInAssaultScene());
        StartCoroutine(ControlSargeInAssaultScene());
        StartCoroutine(ControlWhistlingAndExplosionInAssaultScene());
        yield return new WaitForSeconds(assaultShot1.time + assaultShot2.time + assaultShot3.time + assaultShot4.time + assaultShot5.time +
            assaultShot6.time + assaultShot7.time);
        yield return null;
        End_Cutscene(sceneID: 2);
    }

    public void TriggerFrontGateObjective() {
        _gc.Set_CurrObjective_Name(previous: Objectives[1], next: Objectives[2]);
        _gc.Set_CurrObjective_Location(frontGateObjPos.position);
    }

    public void ConcludeMission() {
        GlobalControl.NumCheckpointsReached = 0;
        _gc.EndMission(didSargeSucceed: true, lvlPlayed: 11);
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

        audioHandler.Start_OrStop_Moozik(isStarting: true, delayBetweenReplays: 45f);

        if (sceneID == 1) {
            coastalSFX.Play();
            globalControl.Set_CurrObjective_Name(Objectives[sceneID - 1], Objectives[sceneID]);
            globalControl.Set_CurrObjective_Location(surgeSuppressorObjPos.position);
        }
        else if (sceneID == 2) {
            globalControl.Set_CurrObjective_Name(Objectives[sceneID], Objectives[sceneID + 1]);
            globalControl.Set_CurrObjective_Location(portalObjPos.position);
            GrimmAssaultScene.SetActive(false);
            GrimmsGuard1.SetActive(false);
            GrimmsGuard2.SetActive(false);
            GrimmsBoat.enabled = false;
            FrontGate.SetDoorOpenOrClosed(isSettingOpen: true);

            // These two functions should have been combined but the game has matured too much and I don't want to break cutscenes.
            SetVisible_GameplaySarge(isSettingVisible: true);
            Sarge.TryGetComponent_HardCodedErrorMsg<Visible>(out Visible v);
            v.SetCharacterVisible(isSettingVisible: true);

            EndLvlTrigger.enabled = true;
        }

        MiniMap.SetActive(true);
        Reset_Sarge_OnMiniMap();
    }
}
