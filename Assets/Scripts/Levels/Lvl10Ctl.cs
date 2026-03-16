using StarterAssets;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Lvl10Ctl : LevelController, IStartCutscene
{
    public CameraSequence CamSeq { get; set; }
    public GlobalControl globalControl { get => _gc; set => _gc = value; }

    [SerializeField] private Transform ScorchObjPos;
    [SerializeField] private Transform PortalObjPos;
    [SerializeField] private MusicUpdater NearEndLvlUpdater;
    [SerializeField] private GameObject UnarmedSargeFalling;
    [SerializeField] private GameObject UnarmedSargeLanding;
    [SerializeField] private GameObject UnarmedSargeStanding;
    [SerializeField] private GameObject ArmedSargeDiving;
    [SerializeField] private GameObject ArmedSargeOutro;
    [SerializeField] private Animator PlastroAnim;
    [SerializeField] private Animator NikkiAnim;
    [SerializeField] private GameObject Scorch;
    [SerializeField] private GameObject ScorchOutro;
    [SerializeField] private Transform Sarge_Starts_Falling_Here_In_Intro;
    [SerializeField] private Transform Sarge_Lands_Here_In_Intro;
    [SerializeField] private Transform Sarge_Talks_Here_In_Intro;
    [SerializeField] private Transform Sarge_Starts_Diving_Here;
    [SerializeField] private GameObject Dummy_M16;
    [SerializeField] private Transform Dummy_Rifle_Spawns_Here_Intro_Shot_2;
    [SerializeField] private Transform Sarge_Spawns_Here_In_Outro;
    [SerializeField] private Transform Sarge_Runs_Here_In_Outro;
    [SerializeField] private Transform Scorch_Spawns_Here_In_Outro;
    [SerializeField] private Transform Scorch_Runs_Here_In_Outro;
    [SerializeField] private GameObject Charge_In_Sarges_Hand;
    [SerializeField] private GameObject Charge_To_Be_Spawned_On_Ground;
    [SerializeField] private Transform Charge_Spawns_Here_In_Outro;
    [SerializeField] private Explosive explosionInOutro;
    [SerializeField] private AudioClip whistlingSFX;
    [SerializeField] private AudioClip explSFX;
    [SerializeField] private Transform WhistlingCamShakePosRot;
    [SerializeField] private float camShakeIntensity;
    [SerializeField] private float camShakeTime;
    [SerializeField] private string PathToSearchInCinematicSargesObjectHierarchy;

    private string introStr1, introStr2, introStr3, introStr4, introStr5, introStr6, introStr7;

    private string rescueStr1, rescueStr2, rescueStr3, rescueStr4, rescueStr5, rescueStr6, rescueStr7, rescueStr8,
    rescueStr9, rescueStr10, rescueStr11, rescueStr12;

    private string outroStr1, outroStr2, outroStr3;

    private int _animIDDepositMine, _animIDBeingCocky, _animIDFallingDown, _animIDAngryPoint, _animIDScorchRun;

    [SerializeField] private CameraShot introShot1;// Sarge falls
    [SerializeField] private CameraShot introShot2;// Sarge lands
    [SerializeField] private CameraShot introShot3;// Plastro: 'You fool'
    [SerializeField] private CameraShot introShot4;// Sarge: 'Plastro, where's Vikki'
    [SerializeField] private CameraShot introShot5;// Sarge: 'If anything's'
    [SerializeField] private CameraShot introShot6;// Plastro: 'Ooh, I'm shaking'
    [SerializeField] private CameraShot introShot7;// Whistling Sound
    [SerializeField] private CameraShot introShot8;// Everybody falls
    [SerializeField] private CameraShot introShot9;// Plastro: 'What's going on'
    [SerializeField] private CameraShot introShot10; // Sarge dives into hole
    [SerializeField] private CameraShot introShot11; // Plastro: 'What a shame'
    [SerializeField] private CameraShot introShot12; // Nikki: 'I want that'

    [SerializeField] private CameraShot rescueShot1; // Sarge: Scorch!
    [SerializeField] private CameraShot rescueShot2; // Scorch: Sarge!
    [SerializeField] private CameraShot rescueShot3; // Sarge: That was you
    [SerializeField] private CameraShot rescueShot4; // Scorch: Yes, Sergeant
    [SerializeField] private CameraShot rescueShot5; // Sarge: That big boom helped...
    [SerializeField] private CameraShot rescueShot6; // Scorch: And return to
    [SerializeField] private CameraShot rescueShot7; // Sarge: 'Plastered'? Does this
    [SerializeField] private CameraShot rescueShot8; // Scorch: No, 'PLASTERED'. Anyone... has a limited amount...
    [SerializeField] private CameraShot rescueShot9; // Sarge: But your feet look... ... at least we won't freeze...

    [SerializeField] private CameraShot outroShot1; // Sarge: 'You're first'
    [SerializeField] private CameraShot outroShot2; // Scorch: 'Hey Sarge'
    [SerializeField] private CameraShot outroShot3; // Sarge: 'Quit jabbering'
    [SerializeField] private CameraShot outroShot4; // Sarge sets the charge, runs off.
    [SerializeField] private CameraShot outroShot5; // charge explodes

    private ThirdPersonController sargeController;

    // Start is called before the first frame update
    void Start() {
        Objectives = new List<string>(){
            "",
            "Rescue Scorch",
            "Escort Scorch to Portal"
        };

        CheckpointCheck();

        _animIDDepositMine = Animator.StringToHash("DepositMine");
        _animIDBeingCocky = Animator.StringToHash("BeingCocky");
        _animIDFallingDown = Animator.StringToHash("FallingDown");
        _animIDAngryPoint = Animator.StringToHash("AngryPoint");
        _animIDScorchRun = Animator.StringToHash("ScorchRun");

        Sarge.TryGetComponent_HardCodedErrorMsg<ThirdPersonController>(out sargeController);

        introStr1 = $"You fool! Did you really think you could have slipped into my fortress so easily?";//plastro
        introStr2 = $"<color={_gc.enemyHtml}>Plastro</color>, where's <color={_gc.playerHtml}>Vikki</color>?";//sarge
        introStr3 = $"If anything's happened to her, the <color={_gc.playerHtml}>{_gc.playerCol} Army</color> will show you " +
            $"no mercy.";//sarge
        introStr4 = "Ooh... I'm shaking in my plastic boots! Don't worry, she's safe in that big building over there.";//plastro
        // whistling sound, then big explosion
        // everybody falls down.
        introStr5 = $"What's going on?! I didn't order any bombardment!";//plastro
        // We see Sarge dive down the nearby hole.
        introStr6 = $"What a shame. I guess <color={_gc.playerHtml}>Sergeant Hawk's</color> interrogation will have to wait.";//plastro
        introStr7 = $"I want that hole filled in now!";//nikki

        rescueStr1 = $"<color={_gc.playerHtml}>Scorch</color>! Am I glad to see you!";//sarge
        rescueStr2 = $"<color={_gc.playerHtml}>Sarge!</color> I didn't know you were here. Otherwise I wouldn't have launched " +
            $"those rockets.";//scorch
        rescueStr3 = $"That was you?!";//sarge
        rescueStr4 = $"Yes, Sergeant. I knew <color={_gc.enemyHtml}>Plastro</color> was in that general vicinity and I thought " +
            $"I could end this war with one big boom.";//scorch
        rescueStr5 = $"That big boom helped me escape, so thanks. Anyway, we've got to get back to the " +
            $"<color={_gc.spyHtml}>Portal</color>.";// sarge
        rescueStr6 = $"And return to <color={_gc.enemyHtml}>Fort Plastro</color>? No way, I'd rather stay here and be plastered.";//scorch
        rescueStr7 = $"'Plastered'? Does this look like R 'n' R to you, soldier?!";//sarge
        rescueStr8 = $"No, PLASTERED. Anyone who enters this world from ours...";// scorch
        rescueStr9 = $"Has a limited amount of time before they freeze solid like a statue! It's already happening " +
            "to my hands, Sarge... I can't pick up a weapon."; //scorch
        rescueStr10 = $"But your feet look fine, so follow me and we'll get you fixed up at base.";//sarge
        rescueStr11 = $"At least we won't freeze in <color={_gc.enemyHtml}>Fort Plastro</color>."; // sarge

        outroStr1 = "You're first. I'll set the charges, and then follow.";
        outroStr2 = $"Hey <color={_gc.playerHtml}>Sarge</color>, you always set the charges. You know how much I love TNT.";
        outroStr3 = "Quit jabbering and get going.";

        CamSeq = new CameraSequence(new List<CameraShot>() {
            introShot1 , introShot2 , introShot3 , introShot4 , introShot5 , introShot6 , introShot7 , introShot8 , introShot9 , introShot10 ,
            introShot11, introShot12,
            rescueShot1, rescueShot2, rescueShot3, rescueShot4, rescueShot5, rescueShot6, rescueShot7, rescueShot8, rescueShot9,
            outroShot1 , outroShot2 , outroShot3 , outroShot4 , outroShot5
        });

        if (!loadedFromCheckpoint)
            Start_Cutscene(sceneID: 1);
        else
            starterAssetsInputs.IsInPlayerActionMap = true;
    }

    private IEnumerator ControlM16InIntro() {
        // Presumably because of the physics engine, this object is not reliably destroyed in End_Cutscene() if cloned here. :(
        Dummy_M16.TryGetComponent_HardCodedErrorMsg<Rigidbody>(out Rigidbody rb);
        rb.AddRelativeTorque(new Vector3(1, 0, 1));
        // this is local, not world coords.
        rb.AddForce(Vector3.forward);// The portal is facing in the positive z direction.
        yield return new WaitForSeconds(introShot1.time);

        var shot2Rifle = GameObject.Instantiate(Dummy_M16, Dummy_Rifle_Spawns_Here_Intro_Shot_2.position, Dummy_Rifle_Spawns_Here_Intro_Shot_2.rotation);
        shot2Rifle.name = "shot 2 rifle";
        cutsceneSpawns.Add(shot2Rifle);
        Dummy_M16.DoAction_Recursively_OnSelf_AndChildeObjects((obj) => {
            if (obj.TryGetComponent<Renderer>(out Renderer r)) {
                r.enabled = false;
            }
        });
        yield return new WaitForSeconds(introShot2.time + 1f);
        shot2Rifle.DoAction_Recursively_OnSelf_AndChildeObjects((obj) => {
            if (obj.TryGetComponent<Renderer>(out Renderer r)) {
                r.enabled = false;
            }
        });
    }

    private IEnumerator ControlSargeInIntro() {
        var unarmed_Sarge_falling = GameObject.Instantiate(UnarmedSargeFalling, Sarge_Starts_Falling_Here_In_Intro.position, Sarge_Starts_Falling_Here_In_Intro.rotation);
        unarmed_Sarge_falling.name = "unarmed_Sarge_Intro";
        unarmed_Sarge_falling.DoAction_Recursively_OnSelf_AndChildeObjects((obj) => {
            if (obj.TryGetComponent<Renderer>(out Renderer r)) {
                r.material = GlobalControl.MaterialList[FactionHelper.Global_PlayerFactionSelection];
            }
        });
        cutsceneSpawns.Add(unarmed_Sarge_falling);
        StartCoroutine(unarmed_Sarge_falling.transform.Lerp_Transform_ToAnotherSpot(Sarge_Lands_Here_In_Intro.position, introShot1.time + 0.5f));
        yield return new WaitForSeconds(introShot1.time);
        unarmed_Sarge_falling.DoAction_Recursively_OnSelf_AndChildeObjects((obj) => {
            if (obj.TryGetComponent<Renderer>(out Renderer r)) {
                r.enabled = false;
            }
            if (obj.TryGetComponent<Collider>(out Collider c)) {
                c.enabled = false;
            }
        });

        var unarmed_Sarge_Landing = GameObject.Instantiate(UnarmedSargeLanding, Sarge_Lands_Here_In_Intro.position, Sarge_Lands_Here_In_Intro.rotation);
        unarmed_Sarge_Landing.name = "unarmed_Sarge_Landing";
        unarmed_Sarge_Landing.DoAction_Recursively_OnSelf_AndChildeObjects((obj) => {
            if (obj.TryGetComponent<Renderer>(out Renderer r)) {
                r.material = GlobalControl.MaterialList[FactionHelper.Global_PlayerFactionSelection];
            }
        });
        cutsceneSpawns.Add(unarmed_Sarge_Landing);
        yield return new WaitForSeconds(introShot2.time);
        unarmed_Sarge_Landing.DoAction_Recursively_OnSelf_AndChildeObjects((obj) => {
            if (obj.TryGetComponent<Renderer>(out Renderer r)) {
                r.enabled = false;
            }
            if (obj.TryGetComponent<Collider>(out Collider c)) {
                c.enabled = false;
            }
        });

        var unarmed_Sarge_Standing = GameObject.Instantiate(UnarmedSargeStanding, Sarge_Talks_Here_In_Intro.position, Sarge_Talks_Here_In_Intro.rotation);
        unarmed_Sarge_Standing.name = "Unarmed Sarge Standing";
        unarmed_Sarge_Standing.DoAction_Recursively_OnSelf_AndChildeObjects((obj) => {
            if (obj.TryGetComponent<Renderer>(out Renderer r)) {
                r.material = GlobalControl.MaterialList[FactionHelper.Global_PlayerFactionSelection];
            }
        });
        cutsceneSpawns.Add(unarmed_Sarge_Standing);
        yield return new WaitForSeconds(introShot3.time + introShot4.time + introShot5.time);
        unarmed_Sarge_Standing.DoAction_Recursively_OnSelf_AndChildeObjects((obj) => {
            if (obj.TryGetComponent<Renderer>(out Renderer r)) {
                r.enabled = false;
            }
            if (obj.TryGetComponent<Collider>(out Collider c)) {
                c.enabled = false;
            }
        });
        yield return new WaitForSeconds(introShot6.time + introShot7.time + introShot8.time + introShot9.time);

        var divingSarge = GameObject.Instantiate(ArmedSargeDiving, Sarge_Starts_Diving_Here.position, Sarge_Starts_Diving_Here.rotation);
        divingSarge.name = "Diving Sarge";
        cutsceneSpawns.Add(divingSarge);

        yield return new WaitForSeconds(introShot10.time);
        divingSarge.DoAction_Recursively_OnSelf_AndChildeObjects((obj) => {
            if (obj.TryGetComponent<Renderer>(out Renderer r)) {
                r.enabled = false;
            }
        });
    }

    private IEnumerator ControlWhistlingAndExplosionInIntro() {
        GameObject iMakeWhistlingAndExpl = new GameObject("whistle and expl");
        iMakeWhistlingAndExpl.transform.SetPositionAndRotation(WhistlingCamShakePosRot.position, Quaternion.identity);
        var whistlingSFXComponent = iMakeWhistlingAndExpl.AddComponent<AudioSource>();
        whistlingSFXComponent.clip = whistlingSFX;
        whistlingSFXComponent.loop = false;
        whistlingSFXComponent.playOnAwake = false;
        cutsceneSpawns.Add(iMakeWhistlingAndExpl);
        yield return new WaitForSeconds(introShot1.time + introShot2.time + introShot3.time + introShot4.time + introShot5.time +
            introShot6.time);

        whistlingSFXComponent.Play();
        yield return new WaitForSeconds(introShot7.time);

        whistlingSFXComponent.clip = explSFX;
        whistlingSFXComponent.Play();
        var shaker = iMakeWhistlingAndExpl.AddComponent<CameraShakeReceiver>();
        shaker.camReceivingShake = globalControl.CinematicCamera;
        shaker.ShakeOwnedCamera(camShakeIntensity, camShakeTime);
    }

    private IEnumerator ControlPlastroInIntro() {
        yield return new WaitForSeconds(introShot1.time + introShot2.time + introShot3.time + introShot4.time + introShot5.time);
        PlastroAnim.SetTrigger(_animIDBeingCocky);
        yield return new WaitForSeconds(introShot6.time + introShot7.time);
        PlastroAnim.SetTrigger(_animIDFallingDown);
    }

    private IEnumerator ControlNikkiInIntro() {
        yield return new WaitForSeconds(introShot1.time + introShot2.time + introShot3.time + introShot4.time + introShot5.time +
            introShot6.time + introShot7.time);
        NikkiAnim.SetTrigger(_animIDFallingDown);
        yield return new WaitForSeconds(introShot8.time + introShot9.time + introShot10.time + introShot11.time);
        NikkiAnim.SetTrigger(_animIDAngryPoint);
    }

    private IEnumerator ControlIntro() {
        PlayMuzik_IfAvailable(moozikID: 1);
        StartCoroutine(RunIntroDialogue());
        StartCoroutine(Cinematic_CamControl(0, 11, CamSeq));
        StartCoroutine(ControlM16InIntro());
        StartCoroutine(ControlSargeInIntro());
        StartCoroutine(ControlPlastroInIntro());
        StartCoroutine(ControlNikkiInIntro());
        StartCoroutine(ControlWhistlingAndExplosionInIntro());
        
        yield return new WaitForSeconds(introShot1.time + introShot2.time + introShot3.time + introShot4.time + introShot5.time +
            introShot6.time + introShot7.time + introShot8.time + introShot9.time + introShot10.time + introShot11.time +
            introShot12.time);
        End_Cutscene(sceneID: 1);
    }

    private IEnumerator RunIntroDialogue() {
        yield return new WaitForSeconds(introShot1.time + introShot2.time);

        string[] part1Cards = new[] {
            introStr1, introStr2, introStr3, introStr4
        };
        float[] part1Times = new[] {
            introShot3.time, introShot4.time, introShot5.time, introShot6.time
        };
        int e = FactionHelper.Global_EnemyFactionSelection;
        int p = FactionHelper.Global_PlayerFactionSelection;
        int[] part1Factions = new[] { e, p, p, e };
        Run_MultiFactionDialogue(part1Cards, part1Times, part1Factions);

        yield return new WaitForSeconds(introShot3.time + introShot4.time + introShot5.time + introShot6.time);
        yield return new WaitForSeconds(introShot7.time + introShot8.time);//overhead whistling, then everybody falls

        string[] part2Cards = new[] {
            introStr5// what's going on
        };
        float[] part2Times = new[] {
            introShot9.time
        };
        Run_Dialogue(part2Cards, part2Times, FactionHelper.Global_EnemyFactionSelection);

        yield return new WaitForSeconds(introShot9.time + introShot10.time); // Plastro inquires, Sarge escapes down the hole

        string[] part3Cards = new[] {
            introStr6, introStr7// what a shame
        };
        float[] part3Times = new[] {
            introShot11.time, introShot12.time
        };
        Run_Dialogue(part3Cards, part3Times, FactionHelper.Global_EnemyFactionSelection);
    }

    private IEnumerator ControlRescueScene() {
        SargesFootstepVolumeSetting = sargeController.FootstepAudioVolume;
        sargeController.FootstepAudioVolume = 0f;
        sargeController.ResetAllMovement();

        audioHandler.Start_OrStop_Moozik(isStarting: false, 0f);
        PlayMuzik_IfAvailable(moozikID: 2);
        StartCoroutine(RunRescueDialogue());
        NearEndLvlUpdater.ObjectiveCompleted = true;

        var sargeFocusObj = new GameObject("sarge cutscene focus obj");
        sargeFocusObj.transform.parent = Sarge.transform;
        sargeFocusObj.transform.localPosition = Vector3.up * 1.6f;
        rescueShot1.focusObj = rescueShot3.focusObj = rescueShot5.focusObj = rescueShot7.focusObj = rescueShot9.focusObj = sargeFocusObj;
        cutsceneSpawns.Add(sargeFocusObj);
        var scorchFocusObj = new GameObject("scorch cutscene focus obj");
        scorchFocusObj.transform.parent = Scorch.transform;
        scorchFocusObj.transform.localPosition = Vector3.up * 1.6f;
        rescueShot2.focusObj = rescueShot4.focusObj = rescueShot6.focusObj = rescueShot8.focusObj = scorchFocusObj;
        cutsceneSpawns.Add(scorchFocusObj);
        StartCoroutine(Cinematic_CamControl(12, 20, CamSeq));
        yield return new WaitForSeconds(rescueShot1.time + rescueShot2.time + rescueShot3.time + rescueShot4.time + rescueShot5.time +
            rescueShot6.time + rescueShot7.time + rescueShot8.time + rescueShot9.time);

        End_Cutscene(sceneID: 2);
        yield return null;
    }

    private IEnumerator RunRescueDialogue() {
        yield return null;
        string[] cards = new string[] {
            rescueStr1, rescueStr2, rescueStr3, rescueStr4, rescueStr5, rescueStr6, rescueStr7,
            rescueStr8, rescueStr9, // these two are combined into one shot
            rescueStr10, rescueStr11 // so are these two
        };
        float[] times = new float[] {
            rescueShot1.time, rescueShot2.time, rescueShot3.time, rescueShot4.time, rescueShot5.time, rescueShot6.time, rescueShot7.time,
            rescueShot8.time / 2, rescueShot8.time / 2,
            rescueShot9.time / 2, rescueShot9.time / 2
        };
        Run_Dialogue(cards, times, FactionHelper.Global_PlayerFactionSelection);
    }

    private IEnumerator ControlChargeInOutro() {
        yield return new WaitForSeconds(outroShot1.time + .1f);
        Charge_In_Sarges_Hand.DoAction_Recursively_OnSelf_AndChildeObjects((obj) => {
            if (obj.TryGetComponent<Renderer>(out Renderer r)) {
                r.enabled = false;
            }
        });
        var chargeOnGrnd = GameObject.Instantiate(Charge_To_Be_Spawned_On_Ground, Charge_Spawns_Here_In_Outro.position,
            Charge_Spawns_Here_In_Outro.rotation);
        chargeOnGrnd.name = "Charge on Ground in Outro";
        chargeOnGrnd.transform.localScale = Charge_Spawns_Here_In_Outro.localScale;
        cutsceneSpawns.Add(chargeOnGrnd);

        yield return new WaitForSeconds(outroShot2.time + outroShot3.time + outroShot4.time + outroShot5.time / 2f);
        var expl = GameObject.Instantiate(explosionInOutro, Charge_Spawns_Here_In_Outro.position, Charge_Spawns_Here_In_Outro.rotation);
        expl.gameObject.DoAction_Recursively_OnSelf_AndChildeObjects((obj) => {
            if (obj.TryGetComponent<Renderer>(out Renderer r)) {
                r.enabled = false;
            }
        });
        yield return null;
        expl.Explode();
    }

    private IEnumerator ControlSargeInOutro() {
        // he'll be close to the explosion at the end.
        Sarge.TryGetComponent_HardCodedErrorMsg<PlayerHealth>(out PlayerHealth ph);
        ph.CurrHealth = int.MaxValue;

        SetVisible_GameplaySarge(isSettingVisible: false);
        sargeController.FootstepAudioVolume = 0f;
        sargeController.ResetAllMovement();
        Sarge.DoAction_Recursively_OnSelf_AndChildeObjects((obj) => {
            if (obj.TryGetComponent<Collider>(out Collider c))
                c.enabled = false;
        });
        var sargeCopy = GameObject.Instantiate(ArmedSargeOutro, Sarge_Spawns_Here_In_Outro.position, Sarge_Spawns_Here_In_Outro.rotation);
        sargeCopy.name = "sarge in outro";
        string childeName = PathToSearchInCinematicSargesObjectHierarchy;
        //Charge_In_Sarges_Hand = sargeCopy.GetObjectByPredicateFromChildren<string>(childeName,
        //    (childeName, obj) => {
        //        return (string.Compare(childeName, obj.name, StringComparison.OrdinalIgnoreCase) == 0);
        //    });
        var t = sargeCopy.transform.Find(childeName);
        if (t == null) Debug.LogError("Lvl10Ctl Diags: could not find the charge in cinematic sarge's hand for the outro.");
        Charge_In_Sarges_Hand = t.gameObject;
        cutsceneSpawns.Add(sargeCopy);
        sargeCopy.TryGetComponent_HardCodedErrorMsg<Animator>(out Animator anim);
        yield return new WaitForSeconds(outroShot1.time + outroShot2.time + outroShot3.time);
        // set charge, then the root motion in the next animations will take him into the portal.
        anim.SetTrigger(_animIDDepositMine);
    }

    private IEnumerator ControlScorchInOutro() {
        // he'll be close to the explosion at the end.
        Scorch.TryGetComponent_HardCodedErrorMsg<Health>(out Health h);
        h.CurrHealth = int.MaxValue;

        Scorch.DoAction_Recursively_OnSelf_AndChildeObjects((obj) => {
            if (obj.TryGetComponent<Collider>(out Collider c))
                c.enabled = false;
            if (obj.TryGetComponent<Renderer>(out Renderer r))
                r.enabled = false;
        });
        var scorchCopy = GameObject.Instantiate(ScorchOutro, Scorch_Spawns_Here_In_Outro.position, Scorch_Spawns_Here_In_Outro.rotation);
        scorchCopy.name = "scorch in outro";
        cutsceneSpawns.Add(scorchCopy);
        scorchCopy.TryGetComponent_HardCodedErrorMsg<Animator>(out Animator anim);
        yield return new WaitForSeconds(outroShot1.time + outroShot2.time + outroShot3.time);
        anim.SetTrigger(_animIDScorchRun);
    }

    private IEnumerator RunOutroDialogue() {
        yield return null;
        string[] cards = { outroStr1, outroStr2, outroStr3 };
        float[] times = { outroShot1.time, outroShot2.time, outroShot3.time };
        Run_Dialogue(cards, times, FactionHelper.Global_PlayerFactionSelection);
    }

    private IEnumerator ControlOutro() {
        StartCoroutine(RunOutroDialogue());
        StartCoroutine(Cinematic_CamControl(21, 25, CamSeq));
        StartCoroutine(ControlSargeInOutro());
        StartCoroutine(ControlChargeInOutro());
        StartCoroutine(ControlScorchInOutro());
        yield return new WaitForSeconds( outroShot1.time + outroShot2.time + outroShot3.time + outroShot4.time +  outroShot5.time);
        End_Cutscene(sceneID: 3);
    }

    // Update is called once per frame
    void Update()
    {

    }
    public override void Start_Cutscene(int sceneID) {
        MiniMap.SetActive(false);
        sargeInteractor.CutsceneController = this;
        sargeInteractor.CutsceneID = sceneID;
        _gc.SetActive_CinematicMode(true);

        if (sceneID == 1) {
            StartCoroutine(ControlIntro());
        }
        else if (sceneID == 2) {
            StartCoroutine(ControlRescueScene());
        }
        else if (sceneID == 3) {
            StartCoroutine(ControlOutro());
        }
    }

    public void StartLvl10Outro() {
        Start_Cutscene(sceneID: 3);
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

        if (sceneID == 1) {
            audioHandler.Start_OrStop_Moozik(isStarting: true, delayBetweenReplays: 45f);
            globalControl.Set_CurrObjective_Name(Objectives[sceneID - 1], Objectives[sceneID]);
            globalControl.Set_CurrObjective_Location(ScorchObjPos.position);
        }
        else if (sceneID == 2) {
            audioHandler.Start_OrStop_Moozik(isStarting: false, delayBetweenReplays: 0);
            globalControl.Set_CurrObjective_Name(Objectives[sceneID - 1], Objectives[sceneID]);
            globalControl.Set_CurrObjective_Location(PortalObjPos.position);

            Scorch.TryGetComponent_HardCodedErrorMsg<FollowSarge>(out FollowSarge fs);
            fs.enabled = true;
            fs.StartOrStop_FollowingSarge(startingToFollow: true);

            sargeController.FootstepAudioVolume = SargesFootstepVolumeSetting;
        }
        else if (sceneID == 3) {
            GlobalControl.NumCheckpointsReached = 0;
            _gc.EndMission(didSargeSucceed: true, lvlPlayed: 10);
        }
        MiniMap.SetActive(true);
        Reset_Sarge_OnMiniMap();
    }
}
