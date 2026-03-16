using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Lvl12Ctl : LevelController, IStartCutscene {
    public CameraSequence CamSeq { get; set; }
    public GlobalControl globalControl { get => _gc; set => _gc = value; }

    private string introStr1, introStr2, introStr3, introStr4, introStr5, introStr6;
    private string outroStr1, outroStr2, outroStr3, outroStr4;

    [SerializeField] private GameObject UnarmedSargeFalling;
    [SerializeField] private GameObject UnarmedSargeLanding;
    [SerializeField] private GameObject UnarmedSargeStanding;
    [SerializeField] private GameObject Dummy_M16;
    [SerializeField] private Transform Dummy_Rifle_Spawns_Here_Intro_Shot_2;
    [SerializeField] private Transform Sarge_Starts_Falling_Here_In_Intro;
    [SerializeField] private Transform Sarge_Lands_Here_In_Intro;
    [SerializeField] private Transform Sarge_Talks_Here_In_Intro;
    [SerializeField] private AudioSource Sarge_Thud_SFX;
    [SerializeField] private Transform PassObjPos;
    [SerializeField] private Transform RocketObjPos;

    //one shot per string
    [SerializeField] private CameraShot introShot1;// sarge falls
    [SerializeField] private CameraShot introShot2;// sarge lands
    [SerializeField] private CameraShot introShot3;// sarge gets up
    [SerializeField] private CameraShot introShot4;// I've got no orders at the moment
    [SerializeField] private CameraShot introShot5;// assuming she hasn't been
    [SerializeField] private CameraShot introShot6;// (show pass) I've gotta get through that pass
    [SerializeField] private CameraShot introShot7;// (show rocket) ... then over to that rocket
    [SerializeField] private CameraShot introShot8;// (show kitchen window) The rocket can take me to
    [SerializeField] private CameraShot introShot9;// Plastro mentioned

    [SerializeField] private CameraShot outroShot1;// Are these the same types of 
    [SerializeField] private CameraShot outroShot2;// Just tip it toward the giant building
    [SerializeField] private CameraShot outroShot3;// A little gunpowder to light
    [SerializeField] private CameraShot outroShot4;// and up

    // Start is called before the first frame update
    void Start() {
        Objectives = new List<string>(){
            "",
            "Reach the pass",
            "Reach the rocket"
        };
        CheckpointCheck();

        introStr1 = $"I've got no orders at the moment. So I could at least try to find <color={_gc.playerHtml}>Vikki</color> while I'm here.";
        introStr2 = "Assuming she hasn't been plastered already. Assuming she hasn't been executed.";
        introStr3 = $"I've gotta find that pass that <color={_gc.playerHtml}>Scorch</color> mentioned in his debriefing...";
        introStr4 = "...then over to that rocket up there.";
        introStr5 = "The rocket can take me to that giant building.";
        introStr6 = $"<color={_gc.enemyHtml}>Plastro</color> mentioned she was being held in that building. " +
            $"My 'plastic' body should be mostly unharmed by the landing.";

        outroStr1 = $"Are these the same type of rocket that Scorch was playing with? Hmmm, not as hard as I thought.";
        outroStr2 = "Just tip it toward the giant building like so.";
        outroStr3 = "A little gunpowder to light the fuse.";
        outroStr4 = "And up I go!";

        CamSeq = new CameraSequence(new List<CameraShot>() {
        introShot1 , introShot2 , introShot3 , introShot4 , introShot5 , introShot6 , introShot7 , introShot8 , introShot9,
            outroShot1 , outroShot2 , outroShot3 , outroShot4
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

    public override void Start_Cutscene(int sceneID) {
        MiniMap.SetActive(false);
        sargeInteractor.CutsceneController = this;
        sargeInteractor.CutsceneID = sceneID;
        _gc.SetActive_CinematicMode(true);
        if (sceneID == 1)
            StartCoroutine(ControlIntro());
    }

    private IEnumerator ControlSargeInIntro() {
        SetVisible_GameplaySarge(isSettingVisible: false);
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
    }

    private IEnumerator ControlM16InIntro() {
        // Presumably because of the physics engine, this object is not reliably destroyed in End_Cutscene() if cloned here. :(
        Dummy_M16.TryGetComponent_HardCodedErrorMsg<Rigidbody>(out Rigidbody rb);
        rb.AddRelativeTorque(new Vector3(1, 0, -1));
        // this is local, not world coords.
        rb.AddForce(150 * (-Vector3.forward + Vector3.right));// The portal is facing -z, +x
        yield return new WaitForSeconds(introShot1.time);

        var shot2Rifle = GameObject.Instantiate(Dummy_M16, Dummy_Rifle_Spawns_Here_Intro_Shot_2.position, Dummy_Rifle_Spawns_Here_Intro_Shot_2.rotation);
        shot2Rifle.DoAction_Recursively_OnSelf_AndChildeObjects((obj) => {
            obj.layer = LayerMask.NameToLayer("Ground/Opaque"); // so it doesn't cause a raycast issue with the NPCs and also can land
        });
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

    private IEnumerator RunIntroDialogue() {
        yield return new WaitForSeconds(introShot1.time + introShot2.time + introShot3.time);
        string[] introCards = { introStr1, introStr2, introStr3, introStr4, introStr5, introStr6 };
        float[] introTimes = { introShot4.time, introShot5.time, introShot6.time, introShot7.time, introShot8.time, introShot9.time };
        Run_Dialogue(introCards, introTimes, FactionHelper.Global_EnemyFactionSelection);
    }

    private IEnumerator ControlIntro() {
        PlayMuzik_IfAvailable(moozikID: 1);
        StartCoroutine(RunIntroDialogue());
        StartCoroutine(Cinematic_CamControl(0, 8, CamSeq));
        StartCoroutine(ControlSargeInIntro());
        StartCoroutine(ControlM16InIntro());

        yield return new WaitForSeconds(introShot1.time + introShot2.time + introShot3.time + introShot4.time + introShot5.time + introShot6.time
            + introShot7.time + introShot8.time + introShot9.time);
        End_Cutscene(sceneID: 1);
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
            SetVisible_GameplaySarge(isSettingVisible: true);
            audioHandler.Start_OrStop_Moozik(isStarting: true, delayBetweenReplays: 45f);
            globalControl.Set_CurrObjective_Name(Objectives[sceneID - 1], Objectives[sceneID]);
            globalControl.Set_CurrObjective_Location(PassObjPos.position);
        }
    }
}
