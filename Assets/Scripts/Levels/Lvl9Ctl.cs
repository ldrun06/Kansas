using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using UnityEngine;

public class Lvl9Ctl : LevelController, IStartCutscene {

    [SerializeField] private Material FactionColour;
    [SerializeField] private Material VikkisPortraitMat;
    [SerializeField] private Texture[] VikkisPortraitTexes;
    [SerializeField] private Renderer[] FlagRenderers;
    [SerializeField] private Texture[] FlagTexes;
    [SerializeField] private Transform SurgeSuppressorObjectiveLoc;
    [SerializeField] private Transform PortalObjectiveLoc;

    public CameraSequence CamSeq { get; set; }
    public GlobalControl globalControl { get => _gc; set => _gc = value; }

    private string introStr1, introStr2, introStr3, introStr4, introStr5, introStr6, introStr7, introStr8, introStr9,
        introStr10, introStr11, introStr12, introStr13, introStr14, introStr15;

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
    [SerializeField] private CameraShot introShot13;
    [SerializeField] private CameraShot introShot14;
    [SerializeField] private CameraShot introShot15;

    public override void Start_Cutscene(int sceneID) {
        MiniMap.SetActive(false);
        sargeInteractor.CutsceneController = this;
        sargeInteractor.CutsceneID = sceneID;
        _gc.SetActive_CinematicMode(true);

        if (sceneID == 1) {
            StartCoroutine(ControlIntro());
        }
    }

    // Start is called before the first frame update
    void Start() {
        Objectives = new List<string>(){
            "",
            "Disable the fence",
            "Enter the portal"
        };

        CheckpointCheck();
        if (loadedFromCheckpoint && GlobalControl.NumCheckpointsReached > 0)
            DisableTheZappers();

        introStr1 = $"Your daughter <color={_gc.playerHtml}>Vikki</color> gave an admirable resistance, <color={_gc.playerHtml}>Colonel Grimm</color>.";//shot1
        introStr2 = $"But <color={globalControl.enemyHtml}>{_gc.enemyCol}</color>" +
            " interrogators are the best in the world. She cracked under pressure and told us where your base is!";//shot2
        introStr3 = $"It's only a matter of time now. You must surrender or face annihilation!";//shot3
        // Army reporter: 
        introStr4 = $"Okay, sir. We have the other studio set up for your speech to the troops.";//shot4
        // in the other studio, Nikki stands behind Plastro
        introStr5 = $"The hour is at hand when the " +
$"<color={globalControl.enemyHtml}>{FactionHelper.FactionNames[FactionHelper.Global_EnemyFactionSelection]}</color> will take its rightful " +
"place as the most supreme power in the World!";//shot6
        introStr6 = $"Thanks in part to the efforts of my daughter <color={_gc.enemyHtml}>Nikki</color>, we've got the " +
$"<color={globalControl.playerHtml}>{_gc.playerCol} Army</color> right where we want 'em!";//shot7
        introStr7 = $"<color={_gc.playerHtml}>Colonel Grimm's</color> only chance now is to surrender.";//shot7
        // Back in Grimm's office
        introStr8 = "We can't surrender!"; // Sarge // shot8
        introStr9 = $"We have no choice! The " +
$"<color={globalControl.enemyHtml}>{_gc.enemyCol} Army</color> is advancing on all " +
"fronts. We have no defense against their superweapons."; // Grimm //shot9
        introStr10 = $"Then if we destroy their <color={_gc.spyHtml}>Portals</color>, then they won't be able to bring more superweapons in. " +
            "It'll even the odds, sir!"; // Sarge //shot10
        introStr11 = $"It would, and destroying those <color={_gc.spyHtml}>Portals</color> would be a lot easier if you got your squad " +
            $"back together. You've got one squad member left to rescue."; // Grimm //shot11
        introStr12 = $"I read the <color={_gc.spyHtml}>Spy's</color> report, sir. He was taken to <color={_gc.enemyHtml}>Fort Plastro</color> " +
            $"and banished to that strange world on the other side of the <color={_gc.spyHtml}>Portals</color>."; // Sarge shot12
        introStr13 = $"That's right, <color={_gc.playerHtml}>Sarge</color>. And you're going to get him back."; // Grimm shot13
        introStr14 = $"After you rescue <color={_gc.playerHtml}>Scorch</color>, destroy the <color={_gc.spyHtml}>Portal</color> on your way back."; // Grimm shot14
        introStr15 = $"Good luck, <color={_gc.playerHtml}>Sarge</color>."; // Grimm shot15

        foreach (var ren in FlagRenderers) {
            SetTexture_AccordingToGivenFaction(ren.material, FlagTexes, FactionHelper.Global_EnemyFactionSelection);
        }
        SetTexture_AccordingToGivenFaction(VikkisPortraitMat, VikkisPortraitTexes, FactionHelper.Global_PlayerFactionSelection);

        CamSeq = new CameraSequence(new List<CameraShot>() {
            introShot1 , introShot2 , introShot3 , introShot4 , introShot5 , introShot6 , introShot7 , introShot8 , introShot9 , introShot10 ,
            introShot11 , introShot12 , introShot13 , introShot14 , introShot15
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

    public void SetPortalObjective() {
        globalControl.Set_CurrObjective_Location(PortalObjectiveLoc.position);
    }

    private IEnumerator ControlIntro() {
        audioHandler.Start_OrStop_Moozik(isStarting: false, 0f);
        PlayMuzik_IfAvailable(moozikID: 1);
        StartCoroutine(Cinematic_CamControl(0, 14, CamSeq));

        string[] introCards = {
            introStr1 , introStr2 , introStr3 , introStr4 , introStr5 , introStr6 , introStr7 , introStr8 , introStr9 , introStr10 ,
            introStr11 , introStr12 , introStr13 , introStr14 , introStr15
        };
        float[] introTimes = {
            introShot1.time, introShot2.time, introShot3.time, introShot4.time, introShot5.time, introShot6.time, introShot7.time, introShot8.time,
            introShot9.time, introShot10.time, introShot11.time, introShot12.time, introShot13.time, introShot14.time, introShot15.time
        };
        int player = FactionHelper.Global_PlayerFactionSelection;
        int enemy = FactionHelper.Global_EnemyFactionSelection;
        int[] introFactions = {
            enemy, enemy, enemy, enemy, enemy, enemy, enemy,
            player, player, player, player, player, player, player, player
        };
        Run_MultiFactionDialogue(introCards, introTimes, introFactions);
        yield return new WaitForSeconds(introShot1.time + introShot2.time + introShot3.time + introShot4.time + introShot5.time + introShot6.time +
            introShot7.time + introShot8.time + introShot9.time + introShot10.time + introShot11.time + introShot12.time + introShot13.
            time + introShot14.time + introShot15.time);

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
            audioHandler.Start_OrStop_Moozik(isStarting: true, delayBetweenReplays: 45f);
            globalControl.Set_CurrObjective_Name(Objectives[sceneID - 1], Objectives[sceneID]);
            globalControl.Set_CurrObjective_Location(SurgeSuppressorObjectiveLoc.position);
        }
        MiniMap.SetActive(true);
        Reset_Sarge_OnMiniMap();
    }
}
