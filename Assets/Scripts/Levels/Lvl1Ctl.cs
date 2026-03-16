using StarterAssets;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class Lvl1Ctl : LevelController
{
    public List<Texture> SignEntranceTextures;
    public Renderer SignEntranceRen;

    public List<Texture> DummyTextures;
    public List<Texture> BurntDummyTextures;
    public GameObject Dummy_Example;
    public GameObject BurntDummy_Example;
    public List<Transform> DummySpawnLocs;
    public List<Texture> TankDummyTextures;
    public List<Texture> BurntTankDummyTextures;
    public GameObject TankDummy_Example;
    public GameObject BurntTankDummy_Example;
    public List<Transform> TankDummySpawnLocs;

    public StarterAssetsInputs SargesInputs;
    public PlayerInput PlayerInput;

    [SerializeField] private GlobalControl _globalControl;
    public GlobalControl globalControl { get => _globalControl; set => _globalControl = value; }

    void Start()
    {
        SetTexture_AccordingToGivenFaction(SignEntranceRen.material, SignEntranceTextures.ToArray(), FactionHelper.Global_PlayerFactionSelection);

        SargesInputs.IsInPlayerActionMap = true;

        Dummy_Example.TryGetComponent_LogErrorOtherwise<Renderer>(out Renderer ren, $"{Dummy_Example.name}: I need a Material component so I can match the enemy faction's colour!");
        ren.material.SetTexture("_BaseMap", DummyTextures[FactionHelper.Global_EnemyFactionSelection]);
        BurntDummy_Example.TryGetComponent_LogErrorOtherwise<Renderer>(out Renderer burntRen, $"{BurntDummy_Example.name}: I need a Material component so I can match the enemy faction's colour!");
        burntRen.material.SetTexture("_BaseMap", BurntDummyTextures[FactionHelper.Global_EnemyFactionSelection]);
        TankDummy_Example.TryGetComponent_LogErrorOtherwise<Renderer>(out Renderer tRen, $"{TankDummy_Example.name}: I need a Material component so I can match the enemy faction's colour!");
        tRen.material.SetTexture("_BaseMap", TankDummyTextures[FactionHelper.Global_EnemyFactionSelection]);
        BurntTankDummy_Example.TryGetComponent_LogErrorOtherwise<Renderer>(out Renderer btRen, $"{BurntTankDummy_Example.name}: I need a Material component so I can match the enemy faction's colour!");
        btRen.material.SetTexture("_BaseMap", BurntTankDummyTextures[FactionHelper.Global_EnemyFactionSelection]);

        foreach (Transform t in DummySpawnLocs) 
            Instantiate(Dummy_Example, t.position, t.rotation);
        foreach (Transform t in TankDummySpawnLocs)
            Instantiate(TankDummy_Example, t.position, t.rotation);

        audioHandler.Start_OrStop_Moozik(isStarting: true, delayBetweenReplays: 45f);
    }

    // Update is called once per frame
    void Update()
    {
        if (IsTimerRunning) {
            UpdateClock_fromUpdateMethod();
        }

    }

    public void DisplayEndDialogue() {
        Run_FlashDialogue_Sequence($"Congratulations, <color={globalControl.playerHtml}>Sarge</color>. You have completed the <color={globalControl.playerHtml}>{globalControl.playerCol} Army</color> Special Forces training.<br>" +
            $"Objective 1 Completed: Finish the Obstacle Course in time.<br>" +
            $"Objective 2 Completed: Finish the Live Fire Course.", 15f, FactionHelper.Global_PlayerFactionSelection);
            //$"<color={_globalControl.playerHtml}>Sergeant Hawk</color> and <color={_globalControl.playerHtml}>Colonel Grimm</color> escape moments
            //before the <color={_globalControl.playerHtml}>{_globalControl.playerCol} Base</color> is
            //overrun by the <color={_globalControl.enemyHtml}>{_globalControl.enemyCol} Army</color>...";
    }

    public void EndMission() {
        globalControl.EndMission(didSargeSucceed: true, lvlPlayed: 1);
    }

    public override void Start_Cutscene(int sceneID) {
        // no op
    }
}
