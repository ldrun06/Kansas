using StarterAssets;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Animations.Rigging;

public class Lvl7Ctl : LevelController, IStartCutscene {

    [SerializeField] private GameObject Thick;
    [SerializeField] private GameObject CutsceneThick;
    [SerializeField] private GameObject unarmedSarge;
    [SerializeField] private GameObject UnarmedSarge_GrimmsOffice;
    [SerializeField] private GameObject Grimm;
    [SerializeField] private GameObject Plastro;
    [SerializeField] private GameObject Vikkis_Guard;
    [SerializeField] private GameObject m16a1_Copy;
    [SerializeField] private GameObject Huey_Outro;
    [SerializeField] private GameObject Huey_SimulatedInterior;
    [SerializeField] private GameObject Nikki;
    [SerializeField] private GameObject Vikki;
    [SerializeField] private GameObject NikkisBaseballBat;
    [SerializeField] private GameObject FloorLamp1;
    [SerializeField] private GameObject FloorLamp2;
    [SerializeField] private GameObject FloorLamp3;
    [SerializeField] private GameObject FloorLamp4;
    [SerializeField] private GameObject DeskAndLamps;
    [SerializeField] private GameObject Dartboard;
    [SerializeField] private Material vikkiPortraitMat;
    [SerializeField] private Texture[] vikkiPortraitTextures;

    [SerializeField] private Transform Thick_SpawnsHere_AfterRescue;
    [SerializeField] private Transform Nikki_StartsSneaking_Here;
    [SerializeField] private Transform Nikki_FinishesSneaking_Here;
    [SerializeField] private Transform Nikki_StartsBashing_Here;
    [SerializeField] private Transform Nikki_GivesGoodNews_Here;
    [SerializeField] private Transform Nikki_Interrogates_Here;
    [SerializeField] private Transform Nikki_Faces_ThisWay;
    [SerializeField] private Transform Vikki_SitsHere_DuringInterrogation;
    [SerializeField] private Transform Vikki_GetsUpHere_AfterInterrogation;
    [SerializeField] private Transform Vikki_WalksHere_AfterInterrogation;
    [SerializeField] private Transform Vikki_ThenWalksHere_AfterInterrogation;
    [SerializeField] private Transform VikkisGuard_WalksHere_AfterInterrogation; 
    [SerializeField] private Transform VikkisGuard_ThenWalksHere_AfterInterrogation;
    [SerializeField] private Transform Plastro_Reappears_Here;
    [SerializeField] private Transform Plastro_Walks_Here;
    [SerializeField] private Transform Plastro_MovesOutOfTheWay_Here;
    [SerializeField] private Vector3 Nikkis_BatPos_WhileSneaking;
    [SerializeField] private Vector3 Nikkis_BatScale_WhileSneaking;
    [SerializeField] private Transform Nikkis_RightHand;
    [SerializeField] private Transform UnarmedSarge_SpawnsHere_InIntro;
    [SerializeField] private Transform UnarmedSarge_FallsHere_InIntro;
    [SerializeField] private Transform Outro_Huey_SpawnsHere;
    [SerializeField] private Transform Outro_Huey_LandsHere;
    [SerializeField] private Transform Outro_Sarge_SpawnsHere_PickupScene;
    [SerializeField] private Transform Outro_Thick_SpawnsHere_PickupScene;
    [SerializeField] private Transform Outro_Sarge_WalksHere_PickupScene;
    [SerializeField] private Transform Outro_Thick_WalksHere_PickupScene;
    [SerializeField] private Transform Outro_SargeSpawnsHere_AboardHuey;
    [SerializeField] private Transform Outro_ThickSpawnsHere_AboardHuey;
    [SerializeField] private Transform Outro_SargeInOffice_WalksHere;

    [SerializeField] private float UnarmedSarge_TakeThisLong_ToFallDown;
    [SerializeField] private float Nikki_HeadBashing_Delay;
    [SerializeField] private float Vikki_FallDown_Delay;
    [SerializeField] private AudioClip Wooden_Bonk_SFX;

    [Header("Intro Scene")]
    [SerializeField] private CameraShot introShot1; // Sarge falls out of the portal.
    [SerializeField] private CameraShot introShot2;
    [SerializeField] private CameraShot introShot3;
    [SerializeField] private CameraShot introShot4;
    [SerializeField] private CameraShot introShot5; // cam pans to the right.

    [Header("Rescue Scene")]
    [SerializeField] private CameraShot rescueShot1;
    [SerializeField] private CameraShot rescueShot2;
    [SerializeField] private CameraShot rescueShot3;

    [Header("Outro - Vikki Captured")]
    [SerializeField] private CameraShot outroShot1;//Sarge and Thick leave portal
    [SerializeField] private CameraShot outroShot2;//Thick says "up  up and away"
    [SerializeField] private CameraShot outroShot3;//Sarge replies "Yes Thick, we go bye bye"
    [SerializeField] private CameraShot outroShot4;//camera moves backward to show Vikki hiding behind tall grass
    [SerializeField] private CameraShot outroShot5;//"This is Vikki reporting..."
    [SerializeField] private CameraShot outroShot6;//Nikki peaks from behind tree.
    [SerializeField] private CameraShot outroShot7;//Nikki sneaks up with baseball bat.
    [SerializeField] private CameraShot outroShot8;//Nikki hits Vikki on the head with the baseball bat.

    [Header("Outro - Plastro Informed of Capture")]
    [SerializeField] private CameraShot outroShot9;//Plastro: "So let me see if I have this correct." (plus two more lines)
    [SerializeField] private CameraShot outroShot10;//Plastro: "Not only..."
    [SerializeField] private CameraShot outroShot11;//Plastro: "Oh, and also"
    [SerializeField] private CameraShot outroShot12;//ShamedSoldier: "Eh, no sir, that about covers it"
    [SerializeField] private CameraShot outroShot13;//Nikki: "General, good news"
    [SerializeField] private CameraShot outroShot14;//Plastro: "Excellent, I'm a big fan of hers!"
    [SerializeField] private CameraShot outroShot15;//Nikki: "She's in the interrogation room"

    [Header("Outro - Sarge Is Given the Bad News")]
    [SerializeField] private CameraShot outroShot16; // Slow shot of Vikki's portrait.
    [SerializeField] private CameraShot outroShot17; // you sent for me, colonel?
    [SerializeField] private CameraShot outroShot18; // I sent a platoon to secure
    [SerializeField] private CameraShot outroShot19; // When they got there, they found this
    [SerializeField] private CameraShot outroShot20; // In the camera, they found footage of
    [SerializeField] private CameraShot outroShot21; // I hope Vikki's' okay
    [SerializeField] private CameraShot outroShot22; // I don't know, she hasn't been found, yet

    [Header("Outro - Vikki Is Interrogated")]
    [SerializeField] private CameraShot outroShot23; // This is your last chance, you spoiled brat.
    [SerializeField] private CameraShot outroShot24; // Never
    [SerializeField] private CameraShot outroShot25; // Plastro enters
    [SerializeField] private CameraShot outroShot26; // No progress, yet
    [SerializeField] private CameraShot outroShot27; // And I don't think there will be
    [SerializeField] private CameraShot outroShot28; // You got that right, you slimeball!
    [SerializeField] private CameraShot outroShot29; // Guard, take her back to her cell
    [SerializeField] private CameraShot outroShot30; // Guard and Vikki leave
    [SerializeField] private CameraShot outroShot31; // Nikki, you have a lot to learn about interrogation.

    [Header("Outro - Sarge Is Given His Next Mission")]
    [SerializeField] private CameraShot outroShot32; // As much as I want to, I can't prioritize
    [SerializeField] private CameraShot outroShot33; // Back to the mission
    [SerializeField] private CameraShot outroShot34; // That's right, you still don't have
    [SerializeField] private CameraShot outroShot35; // Your mortar man, Shrap
    [SerializeField] private CameraShot outroShot36; // Are you ready for another run?
    [SerializeField] private CameraShot outroShot37; // I was molded ready, sir.
    [SerializeField] private CameraShot outroShot38; // Ice Station Gulag is heavily defended.
    [SerializeField] private CameraShot outroShot39; // An electrical fence surrounds the base.
    [SerializeField] private CameraShot outroShot40; // Once you've done that, radio home.

    [SerializeField] private Transform ThickObjectiveMarker;
    [SerializeField] private Transform PortalObjectiveMarker; 

    [SerializeField] private List<BoxCollider> wayBack_Triggers;

    private string introStr1, introStr2;
    private string rescueStr1, rescueStr2, rescueStr3;
    private string outroStr1, outroStr2, outroStr3, outroStr4, outroStr5, outroStr6, outroStr7, outroStr8, outroStr9, outroStr10,
        outroStr11, outroStr12, outroStr13, outroStr14, outroStr15, outroStr16, outroStr17, outroStr18, outroStr19, outroStr20,
        outroStr21, outroStr22, outroStr23, outroStr24, outroStr25, outroStr26, outroStr27, outroStr28, outroStr29, outroStr30,
        outroStr31, outroStr32, outroStr33, outroStr34;
    private ThirdPersonController sargeController;
    private int _animID_NikkiSneaking, _animID_NikkiPeeking, _animID_NikkiBashing, _animID_MotionSpeed, _animID_HeadNodding, _animID_AngryPointing,
        _animID_KnockedOut, _animIDSaluteModified, _animIDSitting, _animIDWalkingOut;
    private GameObject WaitingThick;

    public bool IsThickRescued;

    public CameraSequence CamSeq { get; set; }
    public GlobalControl globalControl { get => _gc; set => _gc = value; }

    public override void Start_Cutscene(int sceneID) {
        MiniMap.SetActive(false);
        sargeInteractor.CutsceneController = this;
        sargeInteractor.CutsceneID = sceneID;
        _gc.SetActive_CinematicMode(true);

        if (sceneID == 1) {
            StartCoroutine(Control_Intro());
        }
        else if (sceneID == 2) {
            StartCoroutine(Control_RescueScene());
        }
        else {
            StartCoroutine(Control_Outro());
        }
    }

    // Start is called before the first frame update
    void Start() {
        SetTexture_AccordingToGivenFaction(vikkiPortraitMat, vikkiPortraitTextures, FactionHelper.Global_PlayerFactionSelection);
        _animID_NikkiPeeking = Animator.StringToHash("Peeking");
        _animID_NikkiSneaking = Animator.StringToHash("Sneaking");
        _animID_NikkiBashing = Animator.StringToHash("Bash");
        _animID_MotionSpeed = Animator.StringToHash("MotionSpeed");
        _animID_HeadNodding = Animator.StringToHash("IsHeadNodding");
        _animID_AngryPointing = Animator.StringToHash("AngryPoint");
        _animID_KnockedOut = Animator.StringToHash("KnockedOut");
        _animIDSaluteModified = Animator.StringToHash("SaluteModified");
        _animIDSitting = Animator.StringToHash("Sitting");
        _animIDWalkingOut = Animator.StringToHash("WalkingOut");
        Sarge.TryGetComponent_LogErrorOtherwise<ThirdPersonController>(out sargeController, $"{gameObject.name}: {Sarge.name} needs a ThirdPersonController component!");

        introStr1 = $"I'm starting to feel like Alice in Wonderland...";
        introStr2 = $"Someone's gonna pay for this...";

        rescueStr1 = $"Duhhh... <color={_gc.playerHtml}>Sarge</color>! I wadn't too sure if maybe you'd forgotten about me or what...";
        rescueStr2 = $"<color={_gc.playerHtml}>Thick</color>, How could I forget my heavy machine gunner? We gotta hurry. " +
            $"You're a better climber than I am. Take that wooden beam up there back to the <color={_gc.spyHtml}>Portal</color>.";
        rescueStr3 = $"Duh, um... Ok <color={_gc.playerHtml}>Sarge</color>.";

        outroStr1 = $"Up, up and away!"; //shot 2
        outroStr2 = $"Yes, <color={_gc.playerHtml}>Thick</color>. We go bye-bye.";//shot3
        outroStr3 = $"This is <color={_gc.playerHtml}>Vikki Grimm</color> reporting live from the Black Forest in this exclusive story.";//shot5
        outroStr4 = $"(Vikki in distance) The <color={_gc.playerHtml}>{_gc.playerCol} Army</color> has uncovered the source of the " +
            $"<color={_gc.enemyHtml}>{_gc.enemyCol} Army's</color> secret weapons: a <color={_gc.spyHtml}>Portal</color> to another world!";//shot6 (Nikki peaks around tree)
        outroStr5 = $"From this world, <color={_gc.enemyHtml}>Plastro</color> has brought back tools of mass destruction with which he could " +
            "end the war..."; //shot7 (Nikki sneaks up)
        // Nikki bashes her over the head // shot8
        // Because this is indoors, I decided not to include the explosives that were in the original scene.
        outroStr6 = "So let me see if I have this correct."; // shot9
        outroStr7 = $"Not only did you fail to capture <color={_gc.playerHtml}>Sarge</color>, you let him rescue three members of " +
            $"<color={_gc.playerHtml}>Bravo Company</color>."; // shot10
        outroStr8 = $"Oh, and the <color={_gc.playerHtml}>{_gc.playerCol}</color> captured another <color={_gc.spyHtml}>Portal</color> in the " +
            "process. Am I forgetting anything?";// shot 11
        outroStr9 = "Eh... no sir. That about covers it."; //shot12
        // Nikki enters
        outroStr10 = $"<color={_gc.enemyHtml}>General</color>, good news! I've captured <color={_gc.playerHtml}>Colonel Grimm's</color> " +
            $"daughter, <color={_gc.playerHtml}>Vikki</color>!";//shot13
        outroStr11 = $"Good work, <color={_gc.enemyHtml}>Nikki</color>. Your training is coming along well.";//shot14
        outroStr12 = "I've got her in the interrogation room now, if you're ready.";//shot15

        outroStr13 = $"You sent for me, <color={_gc.playerHtml}>Colonel</color>?";//shot17
        outroStr14 = $"I sent a platoon to secure the <color={_gc.spyHtml}>Portal</color> you returned from.";//shot18
        outroStr15 = "When they got there, they found this.";//shot19
        outroStr16 = $"In the camera, they found footage of <color={_gc.playerHtml}>Vikki</color> being assaulted by a female " +
            $"<color={_gc.enemyHtml}>{_gc.enemyCol}</color> assassin!";//shot20
        outroStr17 = $"I hope <color={_gc.playerHtml}>Vikki</color>'s okay, sir!";//shot21
        outroStr18 = "I don't know, she hasn't been found, yet. We have to assume that the other woman captured her and brought her to enemy territory.";//shot22

        // Nikki and a guard are interrogating Vikki.
        outroStr19 = $"This is your last chance, you spoiled brat. Tell me where the <color={_gc.playerHtml}>{_gc.playerCol} Army's</color> HQ " +
            $"is located.";//shot23
        outroStr20 = "Never!";//shot24
        // Plastro enters. // shot25
        outroStr21 = $"No progress yet, <color={_gc.enemyHtml}>General</color>.";//shot26
        outroStr22 = "And I don't think there will be. As you can see, her loyalty is unbreakable.";//shot27
        outroStr23 = "You got that right, you slimeball!";//shot28
        outroStr24 = "Guard, take her back to her cell. See that she gets a complete meal.";//shot29
        // Guard and Vikki leave the room.//shot30
        outroStr25 = $"<color={_gc.enemyHtml}>Nikki</color>, you have a lot to learn about interrogation. " +
            "Let me give you some pointers...";//shot31

        outroStr26 = $"As much as I want to, I can't prioritize a rescue mission for <color={_gc.playerHtml}>Vikki</color>. " +
            "I don't even know where she's being held right now.";//shot32
        outroStr27 = "Back to the mission, sir?";//shot33
        outroStr28 = $"That's right, you still don't have <color={_gc.playerHtml}>Bravo Company</color> back together.";//shot34
        outroStr29 = $"Your mortar man, <color={_gc.playerHtml}>Shrap</color>, is being held at <color={_gc.enemyHtml}>Ice Station Gulag</color>" +
            ", a prison compound in the Arctic Zone.";//shot35
        outroStr30 = "Are you ready for another run?";//shot36
        outroStr31 = "I was molded ready, sir.";//shot37
        outroStr32 = $"<color={_gc.enemyHtml}>Ice Station Gulag</color> is heavily defended.";//shot38
        outroStr33 = "An electrical fence surrounds the base. You'll have to find its power source and shut it down.";//shot39
        outroStr34 = "Once you've done that, radio home.";//shot40

        Objectives = new List<string>() {
            "",
            $"Rescue <color={_gc.playerHtml}>Thick</color>.",
            $"Return to the <color={_gc.spyHtml}>Portal</color>.",
            ""
        };

        List<CameraShot> l = new() {
            introShot1,
            introShot2,
            introShot3,
            introShot4,
            introShot5,

            rescueShot1,
            rescueShot2,
            rescueShot3,

            outroShot1,
            outroShot2,
            outroShot3,
            outroShot4,
            outroShot5,
            outroShot6,
            outroShot7,
            outroShot8,
            outroShot9,
            outroShot10,
            outroShot11,
            outroShot12,
            outroShot13,
            outroShot14,
            outroShot15,
            outroShot16,// showing Vikki's portrait
            outroShot17,
            outroShot18,
            outroShot19,
            outroShot20,
            outroShot21,
            outroShot22,
            outroShot23,
            outroShot24,
            outroShot25,
            outroShot26,
            outroShot27,
            outroShot28,
            outroShot29,
            outroShot30,
            outroShot31,
            outroShot32,// Grimm laments that he can't mount a rescue for Vikki
            outroShot33,
            outroShot34,
            outroShot35,
            outroShot36,
            outroShot37,
            outroShot38,
            outroShot39,
            outroShot40
        };
        CamSeq = new CameraSequence(l);

        Start_Cutscene(sceneID: 1);
    }

    // Update is called once per frame
    void Update()
    {

    }

    private IEnumerator Throw_M16_OutOfPortal() {
        yield return new WaitForSeconds(.5f);
        //cutsceneSpawns.Add(m16a1_Copy); Presumably because of the physics engine, this object is not reliably destroyed in End_Cutscene(). :(
        m16a1_Copy.TryGetComponent_LogErrorOtherwise<Rigidbody>(out Rigidbody rb, $"{m16a1_Copy.name}: I need a RigidBody component!");
        rb.AddRelativeTorque(new Vector3(0, 1, 1));
        rb.AddForce(-Vector3.forward);// The portal is facing in the negative z direction.
    }

    private IEnumerator Control_Intro() {
        // to protect Thick from enemy NPCs, we set his tag to "Hostile" and allow his faction component to set his faction ID to the badguys'.
        // we yield return null to allow his faction script a frame to do that, then we set his renderers to use the friendly material.
        yield return null;
        StartCoroutine(Throw_M16_OutOfPortal());
        Thick.DoAction_Recursively_OnSelf_AndChildeObjects((obj) => {
            if (obj.TryGetComponent<Renderer>(out Renderer r)) {
                r.material = GlobalControl.MaterialList[FactionHelper.Global_PlayerFactionSelection];
            }
        });

        SetVisible_GameplaySarge(isSettingVisible: false);
        introShot1.time = UnarmedSarge_TakeThisLong_ToFallDown - .05f; // camera shot ends a little early so we have time to relocate unarmed_Sarge off-camera.
        StartCoroutine(Cinematic_CamControl(0, 4, CamSeq));

        var unarmed_Sarge = GameObject.Instantiate(unarmedSarge, UnarmedSarge_SpawnsHere_InIntro.position, UnarmedSarge_SpawnsHere_InIntro.rotation);
        unarmed_Sarge.name = "unarmed_Sarge";
        unarmed_Sarge.DoAction_Recursively_OnSelf_AndChildeObjects((obj) => {
            if (obj.TryGetComponent<Renderer>(out Renderer r)) {
                r.material = GlobalControl.MaterialList[FactionHelper.Global_PlayerFactionSelection];
            }
        });
        cutsceneSpawns.Add(unarmed_Sarge);

        yield return new WaitForSeconds(UnarmedSarge_TakeThisLong_ToFallDown);
        StartCoroutine(unarmed_Sarge.transform.Lerp_Transform_ToAnotherSpot(UnarmedSarge_FallsHere_InIntro.position, introShot2.time - 1f));
        StartCoroutine(unarmed_Sarge.transform.Slerp_Transform(UnarmedSarge_FallsHere_InIntro.rotation, introShot2.time - 1f));
        //unarmed_Sarge.transform.position = UnarmedSarge_FallsHere_InIntro.position;

        PlayMuzik_IfAvailable(moozikID: 1);
        StartCoroutine(Run_IntroDialogue());
        yield return new WaitForSeconds(introShot2.time + introShot3.time + introShot4.time + introShot5.time);

        End_Cutscene(sceneID: 1);
    }

    private IEnumerator Run_IntroDialogue() {
        yield return null;
        string[] scene1Cards = new[] {
            introStr1, introStr2
        };
        float[] scene1Times = new[] {
            introShot2.time + introShot3.time, introShot4.time + introShot5.time// I want Sarge to get up first before he says "someone's gonna pay"
        };
        Run_Dialogue(scene1Cards, scene1Times, FactionHelper.Global_PlayerFactionSelection);
    }
    
    private IEnumerator Control_RescueScene() {
        yield return null;

        // helps if you use gameplay Sarge for this, just like in the Hoover mission.
        var sargeFocusObj = new GameObject();
        sargeFocusObj.transform.parent = Sarge.transform;
        sargeFocusObj.transform.localPosition = Vector3.up * 1.8f; // Sarge's approximate height.
        cutsceneSpawns.Add(sargeFocusObj);
        rescueShot2.focusObj = sargeFocusObj;

        var thickLooksHere = new Vector3(sargeFocusObj.transform.position.x, Thick.transform.position.y, sargeFocusObj.transform.position.z);
        Thick.transform.LookAt(thickLooksHere);

        SargesFootstepVolumeSetting = sargeController.FootstepAudioVolume;
        sargeController.FootstepAudioVolume = 0f;
        sargeController.ResetAllMovement();
        
        StartCoroutine(Run_RescueDialogue());
        StartCoroutine(Cinematic_CamControl(5, 7, CamSeq));
        yield return new WaitForSeconds(rescueShot1.time + rescueShot2.time + rescueShot3.time);
        End_Cutscene(sceneID: 2);
    }

    private IEnumerator Run_RescueDialogue() {
        yield return null;
        string[] scene2Cards = new[] {
            rescueStr1, rescueStr2, rescueStr3
        };
        float[] scene2Times = new[] {
            rescueShot1.time, rescueShot2.time, rescueShot3.time
        };
        Run_Dialogue(scene2Cards, scene2Times, FactionHelper.Global_PlayerFactionSelection);
    }

    private void Remove_StartingThick() {
        foreach (Transform childe in Thick.transform) {// render Thick invisible so Players don't see a delay in his despawn.
            if (childe.gameObject.TryGetComponent<Renderer>(out Renderer r))
                r.enabled = false;
        }
    }

    private IEnumerator Control_Outro() {
        Thick.TryGetComponent_LogErrorOtherwise<MissionFailsOnDespawn>(out MissionFailsOnDespawn mfod, $"{Thick.name}: I need a " +
            $"MissionFailsOnDespawn component!");
        mfod.Set_DestroyedByScript();
        if (WaitingThick != null) {
            WaitingThick.TryGetComponent_LogErrorOtherwise<MissionFailsOnDespawn>(out MissionFailsOnDespawn wtmfod, $"{gameObject.name}: " +
                $"I need a MissionFailsOnDespawn component!");
            wtmfod.Set_DestroyedByScript();
        }
        sargeController.ResetAllMovement();
        _gc.SetActive_CinematicMode(true);
        StartCoroutine(Control_SargeAndThick_InPickupScene_InOutro());
        StartCoroutine(Control_ThickAndSarge_InHueyCabin());
        StartCoroutine(Control_Huey_InPickupScene_InOutro());
        StartCoroutine(Control_Nikki_InOutro());
        StartCoroutine(Control_VikkisGuard());
        StartCoroutine(Control_Plastro_InOutro());
        StartCoroutine(Control_UnarmedSarge_InOutro());
        StartCoroutine(Control_Vikki_InOutro());
        StartCoroutine(Control_OfficeFurniture());
        StartCoroutine(Run_OutroDialogue());
        StartCoroutine(Cinematic_CamControl(8, 47, CamSeq));
        audioHandler.Start_OrStop_Moozik(isStarting: false, 0f);
        PlayMuzik_IfAvailable(2);// middle scene has no music, so the 'sceneID' arg has to be two instead of three.
        yield return new WaitForSeconds(outroShot1.time + outroShot2.time + outroShot3.time + outroShot4.time + outroShot5.time + outroShot6.time +
            outroShot7.time + outroShot8.time + outroShot9.time + outroShot10.time + outroShot11.time + outroShot12.time + outroShot13.time +
            outroShot14.time + outroShot15.time
            + outroShot16.time + outroShot17.time + outroShot18.time + outroShot19.time + outroShot20.time + outroShot21.time + outroShot22.time
            + outroShot23.time + outroShot24.time + outroShot25.time + outroShot26.time + outroShot27.time + outroShot28.time + outroShot29.time
            + outroShot30.time + outroShot31.time + outroShot32.time + outroShot33.time + outroShot34.time + outroShot35.time + outroShot36.time
            + outroShot37.time + outroShot38.time + outroShot39.time + outroShot40.time);
        End_Cutscene(sceneID: 3);
    }

    private IEnumerator Control_SargeAndThick_InPickupScene_InOutro() {
        var cinSarge = SpawnCopy(sargeCinematicScript.gameObject, Outro_Sarge_SpawnsHere_PickupScene, "sargeWhoWalksToHuey", true, .1f);
        cinSarge.TryGetComponent_LogErrorOtherwise<Animator>(out Animator anim, $"{cinSarge.name}: I need an Animator component!");
        anim.SetFloat(_animID_MotionSpeed, 1.4f);
        StartCoroutine(cinSarge.transform.Lerp_Transform_ToAnotherSpot(Outro_Sarge_WalksHere_PickupScene.position, outroShot1.time));

        var cinThick = SpawnCopy(CutsceneThick, Outro_Thick_SpawnsHere_PickupScene, "thickWhoWalksToHuey", true, .1f);
        cinThick.TryGetComponent_LogErrorOtherwise<Animator>(out anim, $"{cinThick.name}: I need an Animator component!");
        anim.SetFloat(_animID_MotionSpeed, 1.4f);
        StartCoroutine(cinThick.transform.Lerp_Transform_ToAnotherSpot(Outro_Thick_WalksHere_PickupScene.position, outroShot1.time));
        yield return new WaitForSeconds(outroShot1.time + .1f);
        cinSarge.DoAction_Recursively_OnSelf_AndChildeObjects((obj) => {
            if (obj.TryGetComponent<Renderer>(out Renderer r))
                r.enabled = false;
        });
        cinThick.DoAction_Recursively_OnSelf_AndChildeObjects((obj) => {
            if (obj.TryGetComponent<Renderer>(out Renderer r)) {
                r.enabled = false;
            }
        });

    }

    private IEnumerator Control_Huey_InPickupScene_InOutro() {
        var hueySpawn = SpawnCopy(Huey_Outro, Outro_Huey_SpawnsHere, "huey_InOutro");
        StartCoroutine(Lerp_HueySound(hueySpawn, outroShot1.time, 0f, 1f));
        yield return Lerp_Obj_PosAndRot(hueySpawn.transform, Outro_Huey_SpawnsHere, Outro_Huey_LandsHere, outroShot1.time);
        yield return new WaitForSeconds(outroShot2.time + outroShot3.time);
        hueySpawn.DoAction_Recursively_OnSelf_AndChildeObjects((obj) => {
            if (obj.TryGetComponent<Renderer>(out Renderer r))
                r.enabled = false;
        });
        Huey_SimulatedInterior.DoAction_Recursively_OnSelf_AndChildeObjects((obj) => {
            if (obj.TryGetComponent<Renderer>(out Renderer r))
                r.enabled = false;
        });
        StartCoroutine(Lerp_HueySound(hueySpawn, outroShot4.time, 1f, 0f));
    }

    private IEnumerator Control_ThickAndSarge_InHueyCabin() {
        yield return new WaitForSeconds(outroShot1.time - .1f);

        var cinSarge = SpawnCopy(sargeCinematicScript.gameObject, Outro_SargeSpawnsHere_AboardHuey, "sargeWhoTalksInHuey", true, .1f);
        cinSarge.TryGetComponent_LogErrorOtherwise<Animator>(out Animator anim, $"{cinSarge.name}: I need an Animator component!");
        anim.SetLayerWeight(2, 1);
        anim.SetBool(_animID_HeadNodding, true);

        var cinThick = SpawnCopy(CutsceneThick, Outro_ThickSpawnsHere_AboardHuey, "thickWhoTalksInHuey", true, .1f);
        cinThick.TryGetComponent_LogErrorOtherwise<Animator>(out anim, $"{cinSarge.name}: I need an Animator component!");
        anim.SetLayerWeight(1, 1);
        anim.SetBool(_animID_HeadNodding, true);
    }

    private IEnumerator Control_OfficeFurniture() {
        yield return new WaitForSeconds(outroShot1.time + outroShot2.time + outroShot3.time + outroShot4.time + outroShot5.time + outroShot6.time +
            outroShot7.time + outroShot8.time + outroShot9.time + outroShot10.time + outroShot11.time + outroShot12.time + outroShot13.time +
            outroShot14.time + outroShot15.time + 1f);//add a buffer in case the player sees them disappear.
        Destroy(FloorLamp1);
        Destroy(FloorLamp2);
        Destroy(FloorLamp3);
        Destroy(FloorLamp4);
        Dartboard.SetActive(true);
        DeskAndLamps.SetActive(true);
    }

    private IEnumerator Control_Nikki_InOutro() {
        var bat = GameObject.Instantiate(NikkisBaseballBat, Nikkis_RightHand);
        bat.name = "Nikkis_Bat";
        bat.transform.localPosition = Nikkis_BatPos_WhileSneaking;
        // Unfortunately, quaternions can't be represented in the inspector. They have to be hard-coded.
        Quaternion Nikkis_BatRot_InHerHand = new Quaternion(0.642325521f, 0.128710732f, -0.207845405f, 0.726396382f);
;
        bat.transform.rotation = Nikkis_BatRot_InHerHand;
        bat.transform.localScale = Nikkis_BatScale_WhileSneaking;

        yield return new WaitForSeconds(outroShot1.time + outroShot2.time + outroShot3.time + outroShot4.time + outroShot5.time);
        Nikki.TryGetComponent_LogErrorOtherwise<Animator>(out Animator anim, $"{Nikki.name}: I need an Animator component!");
        anim.SetTrigger(_animID_NikkiPeeking);
        yield return new WaitForSeconds(outroShot6.time);
        bat.transform.localRotation = new Quaternion(-0.655289173f, 0.368363708f, 0.196028292f, -0.629664302f);
        Nikki.transform.position = Nikki_StartsSneaking_Here.position;
        Nikki.transform.rotation = Nikki_StartsSneaking_Here.rotation;
        anim.SetTrigger(_animID_NikkiSneaking);

        yield return Nikki.transform.Lerp_Transform_ToAnotherSpot(Nikki_FinishesSneaking_Here.position, outroShot7.time);
        Nikki.transform.position = Nikki_StartsBashing_Here.position;
        Nikki.transform.rotation = Nikki_StartsBashing_Here.rotation;
        anim.SetTrigger(_animID_NikkiBashing);

        yield return new WaitForSeconds(outroShot8.time + outroShot9.time + outroShot10.time + outroShot11.time + outroShot12.time);
        if (bat.TryGetComponent<Renderer>(out Renderer batRenderer))
            batRenderer.enabled = false;
        Nikki.transform.position = Nikki_GivesGoodNews_Here.position;
        Nikki.transform.rotation = Nikki_GivesGoodNews_Here.rotation;
        yield return new WaitForSeconds(outroShot13.time + outroShot14.time + outroShot15.time + .1f);// buffer so players don't see her move
        Nikki.transform.position = Nikki_Interrogates_Here.position;
        Nikki.transform.rotation = Nikki_Interrogates_Here.rotation;
        yield return new WaitForSeconds(-.1f + outroShot16.time + outroShot17.time + outroShot18.time + outroShot19.time + outroShot20.time
            + outroShot21.time + outroShot22.time);

        anim.SetTrigger(_animID_AngryPointing);
        yield return new WaitForSeconds(outroShot23.time + outroShot24.time);
        yield return Nikki.transform.Slerp_Transform(Nikki_Faces_ThisWay, 1f);
    }

    private IEnumerator Control_UnarmedSarge_InOutro() {
        UnarmedSarge_GrimmsOffice.TryGetComponent_LogErrorOtherwise<Animator>(out Animator anim, $"{unarmedSarge.name}: I need an Animator component!");
        yield return new WaitForSeconds(outroShot1.time + outroShot2.time + outroShot3.time + outroShot4.time + outroShot5.time + outroShot6.time
            + outroShot7.time + outroShot8.time + outroShot9.time + outroShot10.time + outroShot11.time + outroShot12.time + outroShot13.time
            + outroShot14.time + outroShot15.time + outroShot16.time);
        anim.SetFloat(_animID_MotionSpeed, 2f);
        yield return UnarmedSarge_GrimmsOffice.transform.Lerp_Transform_ToAnotherSpot(Outro_SargeInOffice_WalksHere.position, outroShot17.time / 2f);
        anim.SetTrigger(_animIDSaluteModified);
        anim.SetFloat(_animID_MotionSpeed, 0f);
    }

    private IEnumerator Control_Vikki_InOutro() {
        float diff = Vikki_FallDown_Delay - Nikki_HeadBashing_Delay;
        yield return new WaitForSeconds(outroShot1.time + outroShot2.time + outroShot3.time + outroShot4.time + outroShot5.time + outroShot6.time + outroShot7.time - diff);
        Vikki.TryGetComponent_LogErrorOtherwise<Animator>(out Animator vAnim, $"{Vikki.name}: I need an Animator component!");
        vAnim.SetTrigger(_animID_KnockedOut);
        var src = Vikki.AddComponent<AudioSource>();
        src.clip = Wooden_Bonk_SFX;
        src.Play();

        yield return new WaitForSeconds(outroShot8.time + outroShot9.time + outroShot10.time + outroShot11.time + outroShot12.time
            + outroShot13.time + outroShot14.time + outroShot15.time
            + outroShot16.time + outroShot17.time + outroShot18.time + outroShot19.time + outroShot20.time + outroShot21.time + outroShot22.time - 1f);

        Vikki.transform.position = Vikki_SitsHere_DuringInterrogation.position;
        Vikki.transform.rotation = Vikki_SitsHere_DuringInterrogation.rotation;
        vAnim.SetTrigger(_animIDSitting);

        yield return new WaitForSeconds(1f + outroShot23.time + outroShot24.time + outroShot25.time + outroShot26.time + outroShot27.time
            + outroShot28.time + 1f);
        Vikki.transform.position = Vikki_GetsUpHere_AfterInterrogation.position;
        Vikki.transform.rotation = Vikki_GetsUpHere_AfterInterrogation.rotation;
        yield return new WaitForSeconds(outroShot29.time - 1f);
        vAnim.SetTrigger(_animIDWalkingOut);
        // give her how much time to get up?
        yield return new WaitForSeconds(2.4f);
        vAnim.SetFloat(_animID_MotionSpeed, 1.2f);

        // then walk out of the room in front of her guard during shot30.
        yield return Vikki.transform.Lerp_Transform_ToAnotherSpot(Vikki_WalksHere_AfterInterrogation.position, outroShot30.time);
        yield return Vikki.transform.Lerp_Transform_ToAnotherSpot(Vikki_ThenWalksHere_AfterInterrogation.position, outroShot31.time);
    }

    private IEnumerator Control_Plastro_InOutro() {
        Plastro.TryGetComponent_LogErrorOtherwise<Animator>(out Animator anim, $"{Plastro.name}: I need an Animator component!");
        anim.SetFloat(_animID_MotionSpeed, 0.0f);
        yield return new WaitForSeconds(outroShot1.time + outroShot2.time + outroShot3.time + outroShot4.time + outroShot5.time + outroShot6.time + outroShot7.time
            + outroShot8.time + outroShot9.time + outroShot10.time + outroShot11.time + outroShot12.time);
        Plastro.transform.LookAt(Nikki.transform, Vector3.up);
        yield return new WaitForSeconds(outroShot13.time + outroShot14.time + outroShot15.time);
        Plastro.DoAction_Recursively_OnSelf_AndChildeObjects((obj) => {
            if (obj.TryGetComponent<Renderer>(out Renderer r))
                r.enabled = false;
        });
        yield return new WaitForSeconds(outroShot16.time + outroShot17.time + outroShot18.time + outroShot19.time + outroShot20.time + outroShot21.time + outroShot22.time
            + outroShot23.time); // he's moving (not walking) into position during shot 24, he's in the scene in shot25. Unity can't just instantaneously spawn him.
        Plastro.DoAction_Recursively_OnSelf_AndChildeObjects((obj) => {
            if (obj.TryGetComponent<Renderer>(out Renderer r))
                r.enabled = true;
        });
        Plastro.transform.position = Plastro_Reappears_Here.position;
        Plastro.transform.rotation = Plastro_Reappears_Here.rotation;
        anim.SetFloat(_animID_MotionSpeed, 1.2f);
        yield return new WaitForSeconds(outroShot24.time);
        yield return Plastro.transform.Lerp_Transform_ToAnotherSpot(Plastro_Walks_Here.position, outroShot25.time);
        anim.SetFloat(_animID_MotionSpeed, 0f);
        yield return new WaitForSeconds(outroShot26.time + outroShot27.time + outroShot28.time + outroShot29.time + outroShot30.time / 2f);
        // Need a time cusion because Plastro will actually start moving slightly before the shot ends.
        Plastro.transform.position = Plastro_MovesOutOfTheWay_Here.position;
        Plastro.transform.rotation = Plastro_MovesOutOfTheWay_Here.rotation;
    }

    private IEnumerator Control_VikkisGuard() {
        Vikkis_Guard.TryGetComponent_LogErrorOtherwise<Animator>(out Animator anim, $"{Vikkis_Guard.name}: I need an Animator component!");
        anim.SetFloat(_animID_MotionSpeed, 0);
        Set_Visibility_OfSelf_AndChildeObjects(Vikkis_Guard, false);
        yield return new WaitForSeconds(outroShot1.time + outroShot2.time + outroShot3.time + outroShot4.time + outroShot5.time + outroShot6.time + outroShot7.time
            + outroShot8.time + outroShot9.time + outroShot10.time + outroShot11.time + outroShot12.time + outroShot13.time + outroShot14.time + outroShot15.time
            + outroShot16.time);
        Set_Visibility_OfSelf_AndChildeObjects(Vikkis_Guard, true);

        yield return new WaitForSeconds(outroShot17.time + outroShot18.time + outroShot19.time + outroShot20.time + outroShot21.time + outroShot22.time
            + outroShot23.time + outroShot24.time + outroShot25.time + outroShot26.time + outroShot27.time + outroShot28.time + outroShot29.time);

        // how long does it take Vikki to get up and turn?
        yield return new WaitForSeconds(2.5f);
        anim.SetFloat(_animID_MotionSpeed, 1.5f);
        yield return Vikkis_Guard.transform.Lerp_Transform_ToAnotherSpot(VikkisGuard_WalksHere_AfterInterrogation.position, outroShot30.time);
        yield return Vikkis_Guard.transform.Lerp_Transform_ToAnotherSpot(VikkisGuard_ThenWalksHere_AfterInterrogation.position, outroShot31.time);
    }

    private IEnumerator Run_OutroDialogue() {
        //Sarge and Thick
        yield return null;
        yield return new WaitForSeconds(outroShot1.time);
        string[] departureSceneCards = new[] {
            outroStr1, outroStr2
        };
        float[] departureSceneTimes = new[] {
            outroShot2.time, outroShot3.time
        };
        Run_Dialogue(departureSceneCards, departureSceneTimes, FactionHelper.Global_PlayerFactionSelection);
        yield return new WaitForSeconds(outroShot2.time + outroShot3.time + outroShot4.time);

        // Vikki and Nikki
        string[] captureSceneCards = new[] {
            outroStr3, outroStr4, outroStr5
        };
        float[] captureSceneTimes = new[] {
            outroShot5.time, outroShot6.time, outroShot7.time
        };
        Run_Dialogue(captureSceneCards, captureSceneTimes, FactionHelper.Global_PlayerFactionSelection);
        yield return new WaitForSeconds(outroShot5.time + outroShot6.time + outroShot7.time + outroShot8.time);

        // Plastro is given the good news
        string[] goodNewsSceneCards = new[] {
            outroStr6, outroStr7, outroStr8, outroStr9, outroStr10, outroStr11, outroStr12
        };
        float[] goodNewsSceneTimes = new[] {
            outroShot9.time, outroShot10.time, outroShot11.time, outroShot12.time, outroShot13.time, outroShot14.time, outroShot15.time
        };
        Run_Dialogue(goodNewsSceneCards, goodNewsSceneTimes, FactionHelper.Global_EnemyFactionSelection);
        yield return new WaitForSeconds(outroShot9.time + outroShot10.time + outroShot11.time + outroShot12.time + outroShot13.time + outroShot14.time
            + outroShot15.time + outroShot16.time); // wait for the shot of Vikki's portrait.
        ////////////////////////////////////////////////////////////////
        // Here's where we start with multi-faction dialogue.
        string[] badNewsSceneCards = new[] {
            outroStr13, outroStr14, outroStr15, outroStr16, outroStr17, outroStr18
        };
        float[] badNewsSceneTimes = new[] {
            outroShot17.time, outroShot18.time, outroShot19.time, outroShot20.time, outroShot21.time, outroShot22.time
        };

        // Nikki interrogates Vikki. Nikki's turn.
        string[] interSceneACards = new[] {
            outroStr19
        };
        float[] interSceneATimes = new[] {
            outroShot23.time
        };

        // Nikki interrogates Vikki. Vikki's turn.
        string[] interSceneBCards = new[] {
            outroStr20, ""
        };
        float[] interSceneBTimes = new[] {
            outroShot24.time, outroShot25.time//25 is when the General enters. no dialogue
        };

        // Nikki interrogates Vikki. Nikki and the General's turn.
        string[] interSceneCCards = new[] {
            outroStr21, outroStr22
        };
        float[] interSceneCTimes = new[] {
            outroShot26.time, outroShot27.time
        };

        // Nikki interrogates Vikki. Vikki's turn.
        string[] interSceneDCards = new[] {
            outroStr23
        };
        float[] interSceneDTimes = new[] {
            outroShot28.time
        };

        // Nikki interrogates Vikki. The General's turn.
        string[] interSceneECards = new[] {
            outroStr24, ""
        };
        float[] interSceneETimes = new[] {
            outroShot29.time, outroShot30.time// 30 is when Vikki and the guard leave. No dialogue
        };

        // Nikki interrogates Vikki. The General's turn.
        string[] interSceneFCards = new[] {
            outroStr25
        };
        float[] interSceneFTimes = new[] {
            outroShot31.time
        };

        // Sarge is given his next mission. 
        string[] briefingSceneCards = new[] {
            outroStr26, outroStr27, outroStr28, outroStr29, outroStr30, outroStr31, outroStr32, outroStr33, outroStr34
        };
        float[] briefingSceneTimes = new[] {
            outroShot32.time, outroShot33.time, outroShot34.time, outroShot35.time, outroShot36.time, outroShot37.time, outroShot38.time,
            outroShot39.time, outroShot40.time
        };

        string[] multiFactionCards = badNewsSceneCards.Concat(interSceneACards).Concat(interSceneBCards).Concat(interSceneCCards)
            .Concat(interSceneDCards).Concat(interSceneECards).Concat(interSceneFCards).Concat(briefingSceneCards).ToArray();
        float[] multiFactionTimes = badNewsSceneTimes.Concat(interSceneATimes).Concat(interSceneBTimes).Concat(interSceneCTimes)
            .Concat(interSceneDTimes).Concat(interSceneETimes).Concat(interSceneFTimes).Concat(briefingSceneTimes).ToArray();
        int p = FactionHelper.Global_PlayerFactionSelection, e = FactionHelper.Global_EnemyFactionSelection, n = -1;
        int[] multiFactionFactions = new int[] {p, p, p, p, p, p,// bad news scene
            e, p, n, e, e, p, e, n, e,
            p, p, p, p, p, p, p, p, p // Sarge given next mission
        };

        Run_MultiFactionDialogue(multiFactionCards, multiFactionTimes, multiFactionFactions);
    }

    /// <summary>
    /// Because of his 'Hostile' tag, Thick will spawn with part of his body being the enemy faction colour. So here
    /// we reset each of his childe objects.
    /// </summary>
    /// <returns></returns>
    private IEnumerator Spawn_WaitingThick() {
        WaitingThick = GameObject.Instantiate(Thick, Thick_SpawnsHere_AfterRescue.position, Thick_SpawnsHere_AfterRescue.rotation);
        WaitingThick.name = "waitingThick";
        foreach (Transform childe in WaitingThick.transform) {
            if (childe.gameObject.TryGetComponent<Renderer>(out Renderer r))
                r.material = GlobalControl.MaterialList[FactionHelper.Global_PlayerFactionSelection];
            yield return null;
        }
    }

    public void Set_ObjectiveCompleted_ForWayBack() {
        IsThickRescued = true;
        SoldierSpawner spawner;
        MusicUpdater moo;
        foreach (BoxCollider bc in wayBack_Triggers) {
            //Debug.Log($"Lvl7Ctl diags: bc is {(bc == null ? "null" : "not null")}");
            bc.enabled = true;

            if (bc.TryGetComponent<SoldierSpawner>(out spawner))
                spawner.ObjectiveCompleted = true;
            if (bc.TryGetComponent<MusicUpdater>(out moo) && moo.RequiresCompletedObjective)
                moo.ObjectiveCompleted = true;
        }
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
            _gc.Set_Visibility(visibility: false, m16a1_Copy);
            m16a1_Copy.TryGetComponent_LogErrorOtherwise<BoxCollider>(out BoxCollider bc, $"{m16a1_Copy.name}: I need a BoxCollider component!");
            bc.enabled = false;
            SetVisible_GameplaySarge(isSettingVisible: true);
            globalControl.Set_CurrObjective_Location(ThickObjectiveMarker.position);
        }
        else if (sceneID == 2) {// we're finishing the rescue scene
            sargeController.FootstepAudioVolume = SargesFootstepVolumeSetting;
            StartCoroutine(Spawn_WaitingThick());
            Remove_StartingThick();
            globalControl.Set_CurrObjective_Location(PortalObjectiveMarker.position);
        }
        else if (sceneID == 3) {
            _gc.EndMission(didSargeSucceed: true, lvlPlayed: 7);
        }
        audioHandler.Start_OrStop_Moozik(isStarting: true, 60f);
        MiniMap.SetActive(true);
        Reset_Sarge_OnMiniMap();
    }
}
