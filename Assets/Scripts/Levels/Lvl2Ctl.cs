using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading;
using StarterAssets;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class Lvl2Ctl : LevelController, IStartCutscene
{
    public float ReadingTimeForIntroCard;
    public TextMeshProUGUI introText;
    public Canvas introCanvas;
    public Canvas weaponTextCanvas;
    public Canvas healthCanvas;
    public GameObject Grimm;
    public GameObject Grimms_Radio;
    public GameObject Grimms_RadioReceiver;
    public GameObject Plastro;
    public GameObject BridgeSoldier1;
    public GameObject BridgeSoldier2;
    public GameObject bedThatGetsPushed;
    public Transform newPosOfBed;

    public Transform Flmtrpr_Intro_SpawnSpot;
    public Transform Flmtrpr_Intro_Dest;
    public Transform Huey_Cutscene_StartPos;
    public Transform Huey_Cutscene_EndPos;
    public Transform Tank_Cutscene_StartPos_Shot1;
    public Transform Tank_Cutscene_EndPos_Shot1;
    public Transform Tank_Cutscene_StartPos_Shot3;
    public Transform Tank_Cutscene_EndPos_Shot3;

    [SerializeField] private GameObject SargeCinematic;
    [SerializeField] private Transform Sarge_Intro_StartPos;
    [SerializeField] private Transform Sarge_RescueCutscene_StartPos;
    [SerializeField] private Transform Sarge_Gameplay_StartPos;
    [SerializeField] private Transform Grimm_TakesCover_Here;

    [Header("Grimm's NavMeshAgent settings.")]
    [SerializeField] private float GrimmNMASpeed;
    [SerializeField] private float GrimmNMABaseOffset;
    [SerializeField] private float GrimmNMAObstacleAvoidanceHeight;
    [SerializeField] private float GrimmNMAAngularSpeed;
    [SerializeField] private float GrimmNMAAcceleration;
    [SerializeField] private float GrimmNMAStoppingDistance;
    [SerializeField] private bool GrimmNMAAutoBrakingSetting;

    [SerializeField] private Transform shot1FocusObj;
    [SerializeField] private Transform shot2FocusObj;
    [SerializeField] private Transform shot3FocusObj;
    [SerializeField] private Transform shot4FocusObj;
    [SerializeField] private Transform shot5FocusObj;
    [SerializeField] private Transform shot6FocusObj;
    [SerializeField] private Transform shot7FocusObj;
    [SerializeField] private Transform shot8FocusObj;
    [SerializeField] private Transform shot9FocusObj;
    [SerializeField] private Transform shot10FocusObj;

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
    [SerializeField] private Transform shot5StartPos;
    [SerializeField] private Transform shot5EndPos;
    [SerializeField] private float shot5Time;
    [SerializeField] private Transform shot6StartPos;
    [SerializeField] private Transform shot6EndPos;
    [SerializeField] private float shot6Time;
    [SerializeField] private Transform shot7StartPos;
    [SerializeField] private Transform shot7EndPos;
    [SerializeField] private float shot7Time;
    [SerializeField] private Transform shot8StartPos;
    [SerializeField] private Transform shot8EndPos;
    [SerializeField] private float shot8Time;
    [SerializeField] private Transform shot9StartPos;
    [SerializeField] private Transform shot9EndPos;
    [SerializeField] private float shot9Time;
    [SerializeField] private Transform shot10StartPos;
    [SerializeField] private Transform shot10EndPos;
    [SerializeField] private float shot10Time;

    [SerializeField] private AudioClip whistleSfx;
    [SerializeField] private AudioClip ExplSfx;
    [SerializeField] private AudioClip mGunSfx;
    [SerializeField] private AudioClip m16a1Sfx;

    [SerializeField] private float camShakeIntensity;
    [SerializeField] private float camShakeTime;

    private Animator grimmAnim;
    private Animator sargeCinematicAnim;
    private int _animIDInIntro;
    private int _animIDGrimmLiesDown;
    private ThirdPersonController sargeController;

    // The initial card explaining to the Player that we're in a different world.
    private bool inIntroCard;
    // The sequence that introduces Plastro, Sarge and Grimm.
    private Material textMat;
    private float startFadingAlpha;
    private bool isFadingIn;
    private float readingTimeLeft;
    private float delayBetweenDialogues;
    string str1, str2, str3, str4, str5, str6;
    int t1, t2, t3, t4, t5, t6;

    private GameObject RifleOnTheWall;

    public CameraSequence CamSeq { get; set; }
    public GlobalControl globalControl { get => _gc; set => _gc = value; }

    // Start is called before the first frame update
    void Start() {
        if (!Grimm.TryGetComponent<Animator>(out grimmAnim))
            Debug.LogError("Grimm needs an Animator component!");
        _animIDGrimmLiesDown = Animator.StringToHash("GrimmLiesDown");
        if (!SargeCinematic.TryGetComponent<Animator>(out sargeCinematicAnim))
            Debug.LogError($"Sarge's cinematic doppelganger has no animator!");
        if (!SargeCinematic.TryGetComponent<SargeCinematic>(out sargeCinematicScript))
            Debug.LogError($"Sarge's cinematic doppelganger needs a SargeCinematic script!");
        if (!Sarge.TryGetComponent<ThirdPersonController>(out sargeController))
            Debug.LogError($"{gameObject.name}: Sarge needs a ThirdPersonController script!");
        _animIDInIntro = Animator.StringToHash("InIntro");

        str1 = $"Wakey, wakey, you <color={_gc.playerHtml}>{_gc.playerCol}</color>-skinned buffoons!";
        str2 = $"Time for a high-caliber breakfast in bed!";
        str3 = $"I love the smell of burnt plastic in the morning...";
        str4 = $"<color={_gc.playerHtml}>Colonel</color>! What's going on?";
        str5 = $"Sarge, <color={_gc.enemyHtml}>General Plastro</color> and his <color={_gc.enemyHtml}>{_gc.enemyCol} Army</color> are attacking! Meet me at the helipad for evac.";
        str6 = $"Yes, sir! I'm on my way.";
        t1 = t2 = t3 = 4; t4 = 3; t5 = 5; t6 = 2;
        delayBetweenDialogues = shot4Time + shot5Time + shot6Time + shot7Time;

        List<CameraShot> l = new List<CameraShot>(){
            new CameraShot(shot1StartPos, shot1EndPos, shot1FocusObj.gameObject, shot1Time),
            new CameraShot(shot2StartPos, shot2EndPos, Plastro, shot2Time),
            new CameraShot(shot3StartPos, shot3EndPos, shot3FocusObj.gameObject, shot3Time),
            new CameraShot(shot4StartPos, shot4EndPos, shot4FocusObj.gameObject, shot4Time),
            new CameraShot(shot5StartPos, shot5EndPos, shot5FocusObj.gameObject, shot5Time),
            new CameraShot(shot6StartPos, shot6EndPos, shot6FocusObj.gameObject, shot6Time),
            new CameraShot(shot7StartPos, shot7EndPos, shot7FocusObj.gameObject, shot7Time),
            new CameraShot(shot8StartPos, shot8EndPos, shot8FocusObj.gameObject, shot8Time), // Colonel! What's going on?!
            new CameraShot(shot9StartPos, shot9EndPos, shot9FocusObj.gameObject, shot9Time), // Meet me at the helipad for evac.
            new CameraShot(shot10StartPos, shot10EndPos, shot10FocusObj.gameObject, shot10Time), // Yes, sir! I'm on my way!
        };
        CamSeq = new CameraSequence(l);
        cutsceneSpawns = new List<GameObject>();

        Start_Cutscene(0);
    }

    private IEnumerator Start_Intro() {
        readingTimeLeft = ReadingTimeForIntroCard;
        inIntroCard = true;
        isFadingIn = true;
        startFadingAlpha = 0f;
        textMat = introText.material;
        SetActive_GameplayCanvasses(false);
        introText.text = $"A world exists quite different from our own. And there, a battle rages out of control. A battle between good and evil... ";
        introText.text += $"<color={_gc.playerHtml}>{_gc.playerCol}</color> and <color={_gc.enemyHtml}>{_gc.enemyCol}</color>.";
        while (inIntroCard) {
            Fade_OrRead_IntroCard_Update();
            yield return null;
        }
        
        RifleOnTheWall = Instantiate(GameObject.Find("m16a1_cinematic"));
        cutsceneSpawns.Add(RifleOnTheWall);
        sargeCinematicScript.SetActive_SargesRifle(false);
        RifleOnTheWall.transform.SetParent(null);
        RifleOnTheWall.transform.position = new Vector3(114.607002f, 14.6689997f, 268.25f);
        RifleOnTheWall.transform.rotation = new Quaternion(-0.0160980895f, 0.99958384f, -0.0146029703f, -0.0189666376f);
        RifleOnTheWall.transform.localScale = new Vector3(0.0198765378f, 0.0198765248f, 0.0198765285f);
        RifleOnTheWall.DoAction_Recursively_OnSelf_AndChildeObjects((obj) => {
            if (obj.TryGetComponent<Renderer>(out Renderer r))
                r.material = GlobalControl.MaterialList[FactionHelper.Global_PlayerFactionSelection];
        });

        StartCoroutine(Play_SFX_Delayed(mGunSfx, .5f, -Vector3.right, 5f));
        StartCoroutine(Play_SFX_Delayed(ExplSfx, shot1Time + .3f, -Vector3.forward));
        StartCoroutine(Play_SFX_Delayed(m16a1Sfx, shot1Time + .8f, Vector3.right));
        StartCoroutine(Play_SFX_Delayed(m16a1Sfx, shot1Time + 1.1f, Vector3.right));
        StartCoroutine(Play_SFX_Delayed(ExplSfx, shot1Time + shot2Time + .1f, -Vector3.forward));
        StartCoroutine(Play_SFX_Delayed(m16a1Sfx, shot1Time + shot2Time - .4f, -Vector3.right));
        StartCoroutine(Play_SFX_Delayed(mGunSfx, shot1Time + shot2Time -.25f, -Vector3.right, shot3Time + .25f));
        StartCoroutine(Play_SFX_Delayed(m16a1Sfx, shot1Time + shot2Time - .1f, -Vector3.right));
        StartCoroutine(Play_SFX_Delayed(m16a1Sfx, shot1Time + shot2Time + .2f, -Vector3.right));
        var backOutsideTime = shot1Time + shot2Time + shot3Time + shot4Time + shot5Time + shot6Time + shot7Time + shot8Time + shot9Time;
        StartCoroutine(Play_SFX_Delayed(m16a1Sfx, backOutsideTime + 1.1f, Vector3.right));
        StartCoroutine(Play_SFX_Delayed(m16a1Sfx, backOutsideTime + 1.8f, Vector3.right));
        StartCoroutine(Play_SFX_Delayed(ExplSfx, backOutsideTime + 2.1f, -Vector3.forward));

        StartCoroutine(Control_Flmtrpr());
        StartCoroutine(Control_Plastro());
        StartCoroutine(Explosion_ThatWakesUp_Sarge());
        StartCoroutine(Tank_In_Cutscene());
        StartCoroutine(Huey_In_Cutscene());
        StartCoroutine(Grimms_Visibility());
        StartCoroutine(Move_TheBed_WithDelay());
        StartCoroutine(TwoPart_DialogueControl());
        StartCoroutine(Sarge_Anim());
        StartCoroutine(Cinematic_CamControl());
    }

    private IEnumerator Cinematic_CamControl() {
        globalControl.SetActive_CinematicCam(true);
        foreach (CameraShot cs in CamSeq.shots) {
            globalControl.NewShot_ForCinematicCam(cs);
            while (!globalControl.ReadyForNextCamShot)
                yield return null;
        }
        StartCoroutine(LetSarge_PutAwayRadio_BeforeEndingCutscene());
    }

    private IEnumerator LetSarge_PutAwayRadio_BeforeEndingCutscene() {
        sargeCinematicAnim.SetBool(_animIDInIntro, false);
        yield return new WaitUntil(() => sargeCinematicScript.IsDoneWithRadio);
        End_Cutscene(0);
    }

    private IEnumerator Move_TheBed_WithDelay() {
        yield return new WaitForSeconds(16f);
        float timeForWholeMovement = .6f;
        float timeMoved = 0f;
        Vector3 oldPos = bedThatGetsPushed.transform.position;
        while (timeMoved <= timeForWholeMovement) {
            float lerpProportion = timeMoved / timeForWholeMovement;
            bedThatGetsPushed.transform.position = Vector3.Lerp(oldPos, newPosOfBed.position, lerpProportion);
            timeMoved += Time.deltaTime;
            yield return null;
        }
    }

    private IEnumerator TwoPart_DialogueControl() {
        globalControl.IsInCinematicMode = true;
        Run_Dialogue(new string[] { str1, str2, str3 }, new float[] { t1, t2, t3 }, FactionHelper.Global_EnemyFactionSelection);
        yield return new WaitForSeconds(t1 + t2 + t3 + delayBetweenDialogues);
        Run_Dialogue(new string[] { str4, str5, str6 }, new float[] { t4, t5, t6 }, FactionHelper.Global_PlayerFactionSelection);
    }

    private IEnumerator Sarge_Anim() {
        yield return new WaitForSeconds(t1 + t2 + t3 - .1f);// Can't wait for exactly when shot 4 begins, because it takes time for Sarge to transition to sleeping.
        sargeCinematicAnim.SetBool(_animIDInIntro, true);
    }

    private IEnumerator Tank_In_Cutscene() {
        var cinematicTank = Instantiate(GameObject.Find("CinematicTank"));
        cutsceneSpawns.Add(cinematicTank);
        cinematicTank.tag = "Hostile";
        //movement 1
        cinematicTank.transform.rotation = new Quaternion(0f, 0.664777279f, 0f, -0.747041643f);
        cinematicTank.transform.position = Tank_Cutscene_StartPos_Shot1.position;
        float driveTime = t1;
        float timeMoved = 0f;
        while (timeMoved < driveTime) {
            float proportion = timeMoved / driveTime;
            cinematicTank.transform.position = Vector3.Lerp(Tank_Cutscene_StartPos_Shot1.position, Tank_Cutscene_EndPos_Shot1.position, proportion);
            timeMoved += Time.deltaTime;
            yield return null;
        }

        yield return new WaitForSeconds(t2);// Plastro needs to say "Time for a high-caliber breakfast in bed!" before we move the tank to its second pos.
        //movement2
        cinematicTank.transform.rotation = new Quaternion(0, 0.989577115f, 0, -0.144004375f);
        cinematicTank.transform.position = Tank_Cutscene_StartPos_Shot3.position;
        driveTime = t3 + .1f;
        timeMoved = 0f;
        while (timeMoved < driveTime) {
            float proportion = timeMoved / driveTime;
            cinematicTank.transform.position = Vector3.Lerp(Tank_Cutscene_StartPos_Shot3.position, Tank_Cutscene_EndPos_Shot3.position, proportion);
            timeMoved += Time.deltaTime;
            yield return null;
        }
        Destroy(cinematicTank);
    }

    private IEnumerator Play_SFX_Delayed(AudioClip clip, float delay, Vector3 posRelativeToCam, float howLongToPlay = 0f) {
        yield return new WaitForSeconds(delay);
        GameObject offScreenSFX = new GameObject("offScreenSFX");
        cutsceneSpawns.Add(offScreenSFX);
        offScreenSFX.transform.parent = globalControl.CinematicCamera.transform;
        var audio = offScreenSFX.AddComponent<AudioSource>();

        offScreenSFX.transform.localPosition = posRelativeToCam;
        audio.clip = clip;
        audio.Play();
        if (howLongToPlay > 0f) {
            yield return new WaitForSeconds(howLongToPlay);
            audio.Stop();
        }
        yield return new WaitUntil(() => !audio.isPlaying);
        Destroy(offScreenSFX);
    }

    private IEnumerator Huey_In_Cutscene() {
        yield return new WaitForSeconds(t1 - .1f);// Huey should be visible shortly before shot1.
        var cinematicHuey = Instantiate(GameObject.Find("Huey"));
        cutsceneSpawns.Add(cinematicHuey);
        cinematicHuey.tag = "Hostile";
        cinematicHuey.transform.rotation = new Quaternion(0.0926266983f, -0.805048406f, 0.0669739619f, 0.582092762f);
        cinematicHuey.transform.position = Huey_Cutscene_StartPos.position;
        float flightTime = t2 + t3 + .1f;
        float timeMoved = 0f;
        while (timeMoved < flightTime) {
            float proportion = timeMoved / flightTime;
            cinematicHuey.transform.position = Vector3.Lerp(Huey_Cutscene_StartPos.position, Huey_Cutscene_EndPos.position, proportion);
            timeMoved += Time.deltaTime;
            yield return null;
        }
        Destroy(cinematicHuey);
    }

    private IEnumerator Control_Flmtrpr() {
        var flmtrpr = Instantiate(GameObject.Find("RunningSoldier_Hostile_FlmTrpr_Example"));
        cutsceneSpawns.Add(flmtrpr);
        flmtrpr.transform.rotation = new Quaternion(0, -0.718821466f, 0, 0.695194721f);
        flmtrpr.transform.position = Flmtrpr_Intro_SpawnSpot.position;
        if (!flmtrpr.TryGetComponent<NavMeshAgent>(out NavMeshAgent nma))
            Debug.LogError("The Flmtrpr needs a navmeshagent!");
        if (!flmtrpr.TryGetComponent<SoldierEngageEnemy>(out SoldierEngageEnemy ee))
            Debug.LogError("The Flmtrpr needs an EngageEnemy script!");
        if (!ee.weaponData.TryGetComponent<AudioSource>(out AudioSource flmsnd))
            Debug.LogError("The flmtrpr's weapon needs an audio source for its flame sound!");
        flmsnd.maxDistance = 1200f;
        ee.SetFlamethrower_Firing(true);
        nma.enabled = true;
        nma.SetDestination(Flmtrpr_Intro_Dest.position);
        //strangely enough, I can't use
        // yield return new WaitUntil(() => nma.remainingDistance < 1f);
        //here since it evaluates to less than 1 at this point.
        //Though it theoretically should evaluate to significantly more than that.
        yield return new WaitUntil(() => Vector3.Distance(flmtrpr.transform.position, Flmtrpr_Intro_Dest.position) < 1f);
        ee.SetFlamethrower_Firing(false);
        Destroy(flmtrpr);
    }

    private IEnumerator Control_Plastro() {
        if (!Plastro.TryGetComponent<AudioSource>(out AudioSource audioSource))
            Debug.LogError("Plastro needs an audiosource!");
        yield return new WaitForSeconds(t1);
        audioSource.Play();
        yield return new WaitForSeconds(t2 + t3 + .1f);
        yield return new WaitUntil(() => !audioSource.isPlaying);
        Plastro.SetActive(false);
    }

    private IEnumerator Grimms_Visibility() {
        Grimm.SetActive(false);
        yield return new WaitForSeconds(shot1Time + shot2Time + .1f);// Grimm should be visible after shot2, plus a decent time cushion.
        Grimm.SetActive(true);
        Grimms_Radio.SetActive(true);
        Grimms_RadioReceiver.SetActive(true);
        // his radiopack should be deactivated during the StopAllCoroutinesSafely() run.
    }

    private IEnumerator Explosion_ThatWakesUp_Sarge() {
        GameObject iScareSargeOutOfBed = new GameObject("iScareSargeOutOfBed");
        cutsceneSpawns.Add(iScareSargeOutOfBed);
        iScareSargeOutOfBed.transform.position = new Vector3(115.700996f, 14.5380001f, 269.441986f);// next to Sarge's bed
        var audio = iScareSargeOutOfBed.AddComponent<AudioSource>();
        var shaker = iScareSargeOutOfBed.AddComponent<CameraShakeReceiver>();
        shaker.camReceivingShake = globalControl.CinematicCamera;

        audio.clip = whistleSfx;
        float len = audio.clip.length;
        yield return new WaitForSeconds(t1 + t2 + t3 + .48f);
        audio.Play();
        yield return new WaitForSeconds(len + .1f);
        audio.Stop();
        yield return new WaitUntil(() => !audio.isPlaying);

        shaker.ShakeOwnedCamera(camShakeIntensity, camShakeTime);

        audio.clip = ExplSfx;
        len = audio.clip.length;
        audio.Play();
        yield return new WaitForSeconds(len + .1f);
        audio.Stop();
        yield return new WaitUntil(() => !audio.isPlaying);

        Destroy(iScareSargeOutOfBed);
    }

    /// <summary>
    /// Meant to be called from within a coroutine.
    /// </summary>
    private void Fade_OrRead_IntroCard_Update() {
        if (isFadingIn) {
            startFadingAlpha += .003f; // set back to .003f once you've finished making the intro.
            SetAlpha(startFadingAlpha);
            if (startFadingAlpha > .99f)
                isFadingIn = false;
        }
        else if (readingTimeLeft > .01f) {
            readingTimeLeft -= Time.deltaTime;
        }
        else {
            readingTimeLeft = 0f;
            startFadingAlpha -= .003f;// set back to .003f once you've finished making the intro.
            SetAlpha(startFadingAlpha);
            if (startFadingAlpha < .01f) {
                inIntroCard = false;
                SetActive_GameplayCanvasses(true);
            }
        }
    }

    private void SetActive_GameplayCanvasses(bool isStartingGameplay) {
        introCanvas.gameObject.SetActive(!isStartingGameplay);
        healthCanvas.gameObject.SetActive(isStartingGameplay);
        weaponTextCanvas.gameObject.SetActive(isStartingGameplay);
    }

    private void SetAlpha(float alpha) {
        Color updatedColour = textMat.color;
        updatedColour.a = Mathf.Clamp(alpha, 0, 1);
        introText.faceColor = updatedColour;
    }

    public override void Start_Cutscene(int sceneID) {
        globalControl.Set_Visibility(visibility: false, Sarge);
        globalControl.Set_Visibility(visibility: true, SargeCinematic);
        sargeCinematicScript.SetActive_AnimationRig(false, 0);
        sargeCinematicScript.SetActive_AnimationRig(true, 1);
        sargeCinematicScript.SetActive_NavMeshAgent(false);

        sargeInteractor.CutsceneController = this;
        sargeInteractor.CutsceneID = 0;
        globalControl.SetActive_CinematicMode(true);
        StartCoroutine(Start_Intro());
    }

    public void End_Cutscene(int sceneID) {
        audioHandler.Start_OrStop_Moozik(isStarting: true, delayBetweenReplays: 45f);
        sargeCinematicScript.IsDoneWithRadio = true;
        sargeCinematicAnim.SetBool(_animIDInIntro, false);
        foreach (GameObject obj in cutsceneSpawns)
            Destroy(obj);
        Stop_AllCoroutines_Safely();
        globalControl.StopAllCoroutines();// to cleanly end the activity in case the Player skipped the cutscene.
        SetActive_GameplayCanvasses(true);

        //The Coroutines would otherwise stop on their own.
        sargeCinematicScript.SetActive_AnimationRig(true, 0);
        sargeCinematicScript.SetActive_SargesRifle(true);
        sargeCinematicScript.SetActive_NavMeshAgent(false);
        sargeInteractor.CutsceneController = null;

        // SargeCinematic is set invisible by this
        sargeCinematicScript.Lerp_SargeCinematic_ToNextSpot(Sarge_RescueCutscene_StartPos.position, false);

        Plastro.SetActive(false);
        grimmAnim.SetBool(_animIDGrimmLiesDown, true);
        StartCoroutine(MoveGrimm_OverTime_ThenAdd_NavmeshAgent());
        globalControl.SetActive_CinematicCam(false);
        globalControl.SetActive_CinematicMode(false);
        globalControl.DialogueCanvas.SetActive(false);// so the dialogue box disappears immediately when player skips dialogue.
        globalControl.Start_OrStop_Moozik(true);
        globalControl.Reset_GameplayTimer();

        BridgeSoldier1.SetActive(true);
        BridgeSoldier2.SetActive(true);
        sargeController.ResetAllMovement();
        Reset_Sarge_OnMiniMap();
        MiniMap.SetActive(true);
        globalControl.Set_CurrObjective_Name("", $"Find and rescue <color={_gc.playerHtml}>Colonel Grimm</color>.");
        // due to what looks like a Unity bug in character relocation, this will be need to be delayed for a few frames.
        //GlobalControl.Set_CurrObjective_Location(Grimm.transform.position);
        globalControl.Toggle_ObjectiveUpdateMenu(true);
        StartCoroutine(this.Invisibly_Lerp_Transform_ToAnother_Spot_WithOptionalAction(Sarge_Gameplay_StartPos.position, Sarge.transform, 1f, doIReappear: true,
            (obj, b) => {
                obj.TryGetComponent_LogErrorOtherwise<PlayerInput>(out PlayerInput input, "Sarge needs a PlayerInput component!");
                if (b)
                    input.DeactivateInput();
                else
                    input.ActivateInput();
            }
        ));
    }

    /// <summary>
    /// This ends the cutscene and sets everything to what they're needed to be later. It's to make sure that skipping the cutscene at certain points doesn't upset the game's
    /// appearance nor gameplay. Needs code added ad-hoc.
    /// </summary>
    private void Stop_AllCoroutines_Safely() {
        Grimm.SetActive(true);
        Grimms_Radio.SetActive(false); // if the player hits the 'action' key during shot nine, the coroutine for that shot (Grimms_Visibility()) would have no way of resetting the radio.
        Grimms_RadioReceiver.SetActive(false);
        StopAllCoroutines();
    }

    /// <summary>
    /// Unity has what I consider to be a bug in its implementation of character relocation. When I test the game in the editor, characters
    /// do not take a straight path to where I'm sending them. Another strange behaviour is that a character's NavMeshAgent component
    /// will gravitate toward a nearby trigger rather than move with its gameObject to the destination.
    /// Maybe it's meant to be this way, but it also takes more than one frame for the character to reach their position.
    /// </summary>
    /// <returns></returns>
    private IEnumerator MoveGrimm_OverTime_ThenAdd_NavmeshAgent() {
        Vector3 dirToMove = (Grimm_TakesCover_Here.position - Grimm.transform.position).normalized;
        NavMeshHit closestHit;
        while (!NavMesh.SamplePosition(Grimm_TakesCover_Here.position, out closestHit, 500, 1)) {
            Grimm.transform.position += dirToMove * 5f * Time.deltaTime;
            yield return null;
        }
        Grimm.transform.position = closestHit.position;
        var nma = Grimm.AddComponent<NavMeshAgent>();
        nma.speed = GrimmNMASpeed;
        nma.angularSpeed = GrimmNMAAngularSpeed;
        nma.acceleration = GrimmNMAAcceleration;
        nma.stoppingDistance = GrimmNMAStoppingDistance;
        nma.autoBraking = GrimmNMAAutoBrakingSetting;
        nma.baseOffset = GrimmNMABaseOffset; //-.2f
        nma.height = GrimmNMAObstacleAvoidanceHeight; //2
        globalControl.Set_CurrObjective_Location(Grimm.transform.position);
    }
}
