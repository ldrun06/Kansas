using Cinemachine;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using System;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using StarterAssets;
using UnityEngine.InputSystem;

[System.Serializable]
public class FactionSprites {
    public List<Sprite> DogtagSprites;
    public List<Sprite> grenSprites;
    public List<Sprite> m16a1Sprites;
    public List<Sprite> sniperRifleSprites;
    public List<Sprite> shotgunSprites;
    public List<Sprite> mgunSprites;
    public List<Sprite> grenLauncherSprites;
    public List<Sprite> mortLauncherSprites;
    public List<Sprite> flamethrowerSprites;
    public List<Sprite> bazookaSprites;
    public List<Sprite> minesweeperSprites;
    public List<Sprite> mineSprites;
    public List<Sprite> tntSprites;
}

[System.Serializable]
public class FactionMaterials {

    public int PlayerFactionSelection;
    public int EnemyFactionSelection;
    [Tooltip("The Tan Nation.")]
    public Material TanRepublic;
    [Tooltip("The Green Nation.")]
    public Material GreenNation;
    [Tooltip("The Red Nation (not in original game, but it's an Army Men official faction).")]
    public Material RedRepublic;
    [Tooltip("The Blue Nation.")]
    public Material BlueNation;
    [Tooltip("The Grey Nation.")]
    public Material GreyNation;
    public List<Material> MaterialsList;

    [Tooltip("The Tan Nation.")]
    public Material TanRepublicFading;
    [Tooltip("The Green Nation.")]
    public Material GreenNationFading;
    [Tooltip("The Red Nation (not in original game, but it's an Army Men official faction).")]
    public Material RedRepublicFading;
    [Tooltip("The Blue Nation.")]
    public Material BlueNationFading;
    [Tooltip("The Grey Nation.")]
    public Material GreyNationFading;
    public List<Material> FadingMaterialsList;
    public List<Material> GlowyMaterialsList;
}

[System.Serializable]
public class PlayerFactionObjects {
    [Tooltip("For setting Player objects' materials depending on Player's faction choice.")]
    public GameObject Sarge;
    public GameObject Sarge_Cinematic;
    public GameObject m16;
    public GameObject SniperRifle;
    public GameObject Shotgun;
    public GameObject MachineGun;
    public GameObject GrenLauncher;
    public GameObject MortarLauncher;
    public GameObject Flamethrower;
    public GameObject FlamethrowerPack;
    public GameObject Bazooka;
    public GameObject MineSweeper;
    public GameObject RadioPack;
    public GameObject ShellCasing;
    public GameObject Gren;
    [Tooltip("Sarge's cutscene doppelganger, Grimm, Vicki et. al.")]
    public List<GameObject> others;
}

[System.Serializable]
public class EnemyFactionObjects {
    [Tooltip("For setting enemy objects' materials depending on Player's enemy faction choice.")]
    public GameObject EnemyCasing;
}

public class AudioSourceThatRemembersTime {
    public AudioSource AudioSource;
    public float TimeInPlay;
    public AudioSourceThatRemembersTime(AudioSource src, float t)
    {
        AudioSource = src;
        TimeInPlay = t;
    }
}

public class GlobalControl : MonoBehaviour
{
    [SerializeField] private int NumCheckpointsReached_InspectorView;
    public static int NumCheckpointsReached;
    public Button EndLvl_RetryButton;
    public Button EndLvl_NxtMssnBttn;
    public Button EndLvl_MainMenuButton;
    public PanelOptions EndLvlMenu_PanelOptions;
    public static Color ButtonHighlightedColour = new Color(.26f, .26f, .26f);
    public static Color ButtonPressedColour = new Color(.8f, .8f, .8f);
    public GameObject ObjectiveUpdateMenu;
    public Transform ObjectiveMarker;
    public Button ObjUpdate_CntBttn;
    public TextMeshProUGUI ObjectivesLabel;
    public Slider AnalogSensitivitySlider;
    public Toggle ReverseXToggle;
    public Toggle ReverseYToggle;
    [SerializeField] private float DefaultAnalogSensitivity;
    [SerializeField] private float DefaultReverseXSetting;
    [SerializeField] private float DefaultReverseYSetting;
    [SerializeField] private float SingleFrameZoomDistance;
    [SerializeField] private TextMeshProUGUI drowningText;

    public enum AIAccuracySetting {
        Poor = 0,
        ModerateAccuracy = 1,
        Deadly = 2
    }
    public enum AISpeedSetting {
        Slow = 0,
        ModerateSpeed = 1,
        Quick = 2
    };
    public enum AIHealthSetting {
        Low = 0,
        Medium = 1,
        High = 2
    };
    public enum ActionMaps {
        Player = 0,
        UI = 1, 
        Cutscene = 2
    }
    public static AIAccuracySetting AIAccuracy = AIAccuracySetting.ModerateAccuracy;
    public static AISpeedSetting AISpeed = AISpeedSetting.ModerateSpeed;
    public static AIHealthSetting AIHealth = AIHealthSetting.Medium;
    /// <summary>
    /// Counts from 1. "Level 0" is the Main Menu.
    /// </summary>
    public static int CurrentLvl;
    public static string[] Levels = new string[] {
        "Boot Camp",
        "Attack",
        "Spy",
        "Bathroom",
        "Riff",
        "Hoover",
        "Garden",
        "Snow",
        "Fort Plastro",
        "Scorch",
        "Showdown",
        "Sandbox",
        "Kitchen",
        "Living Room",
        "The Way Home"
    };
    [Tooltip("How much an enemy's aim varies on the 'Poor' setting.")]
    public float EasyVariance;
    [Tooltip("How much an enemy's aim varies on the 'Moderate' setting.")]
    public float MediumVariance;
    [Tooltip("How much an enemy's aim varies on the 'Deadly' setting.")]
    public float HardVariance;
    public bool isOnRadio;
    public GameObject radioPack;
    [SerializeField] GameObject _healthBarCanvas;
    [SerializeField] GameObject _weaponTextCanvas;
    [SerializeField] private AudioHandler audioHandler;
    [SerializeField] Image _healthBarSprite;
    [SerializeField] public GameObject MineProgressCanvas;
    [SerializeField] private Image MineProgressSprite;
    [SerializeField] Image _crosshair;
    [SerializeField] Image _crosshairSniping;
    public TextMeshProUGUI ammoCnt;
    public Image WpnIcon;
    public Image GrenIcon;
    public TextMeshProUGUI GrenCnt;
    [SerializeField] private float _lowHealthDamage;
    public AudioListener AudioListener;
    public CinemachineVirtualCamera FollowCamera;
    public CinemachineVirtualCamera AimCamera;
    public CinemachineVirtualCamera CinematicCamera;
    public bool ReadyForNextCamShot;
    public bool IsInCinematicMode;
    public Volume vol;
    public float minAimFOV;
    public float maxAimFOV;
    public GameObject PausePanel;
    public GameObject OptionsPanel;
    public GameObject EndLvlPanel;
    public GameObject DialogueCanvas;
    public Image DialogueBckgrnd;
    public TextMeshProUGUI DialogueText;
    public TextMeshProUGUI MssnRslt_DisplayText;
    public TextMeshProUGUI KillCountDisplayText;
    public TextMeshProUGUI MissionTimeDisplayText;
    public float DialogueBoxOpacity;

    public PlayerFactionObjects PlayerFactionObjects;
    public EnemyFactionObjects EnemyFactionObjects;
    public Image PausedDogtag, EndLvlDogtag;
    public FactionSprites FactionSprites;
    public FactionMaterials FactionMaterials;
    public static List<Material> MaterialList;
    public List<Material> FadingMaterialList;
    public List<GameObject> PlayerObjects;
    public List<GameObject> EnemyObjects;

    public string playerCol, enemyCol, spyCol, prisCol, playerHtml, enemyHtml, spyHtml, prisHtml;

    public int KllCnt;
    public float GameplayTimer;
    public static bool IsPaused;
    private Dictionary<Guid, AudioSourceThatRemembersTime> currentlyPlayingAudio;
    private Interactor _playerInteractorScript;
    [SerializeField] private StarterAssetsInputs sargePlayerInput;
    public GameObject FartLeverNotification;
    public bool FartLeverFound;
    public float DefaultMusicLoopDelay;

    public float LowHealthDamage {
        get { return _lowHealthDamage; }
        set { _lowHealthDamage = value; }
    }
    private void Awake() {
        FadingMaterialList = new List<Material>() {
            FactionMaterials.TanRepublicFading,
            FactionMaterials.GreenNationFading,
            FactionMaterials.RedRepublicFading,
            FactionMaterials.BlueNationFading,
            FactionMaterials.GreyNationFading
        };
        MaterialList = new List<Material>() {
            FactionMaterials.TanRepublic,
            FactionMaterials.GreenNation,
            FactionMaterials.RedRepublic,
            FactionMaterials.BlueNation,
            FactionMaterials.GreyNation
        };
        PlayerObjects = new List<GameObject>() {
            PlayerFactionObjects.Sarge,
            PlayerFactionObjects.m16,
            PlayerFactionObjects.SniperRifle,
            PlayerFactionObjects.Shotgun,
            PlayerFactionObjects.MachineGun,
            PlayerFactionObjects.GrenLauncher,
            PlayerFactionObjects.MortarLauncher,
            PlayerFactionObjects.Flamethrower,
            PlayerFactionObjects.FlamethrowerPack,
            PlayerFactionObjects.Bazooka,
            PlayerFactionObjects.MineSweeper,
            PlayerFactionObjects.RadioPack,
            PlayerFactionObjects.ShellCasing,
            PlayerFactionObjects.Gren
        };
        EnemyObjects = new List<GameObject>() {
            EnemyFactionObjects.EnemyCasing
        };
        FactionMaterials.PlayerFactionSelection = FactionHelper.Global_PlayerFactionSelection;
        FactionMaterials.EnemyFactionSelection = FactionHelper.Global_EnemyFactionSelection;
        CycleOrSet_PlayerFactionSelection(isSetting: true);
        KllCnt = 0;

        PausedDogtag.sprite = EndLvlDogtag.sprite = FactionSprites.DogtagSprites[FactionHelper.Global_PlayerFactionSelection];
        if (!PlayerFactionObjects.Sarge.TryGetComponent<Interactor>(out _playerInteractorScript))
            Debug.LogError($"{PlayerFactionObjects.Sarge.name} needs an Interactor component!");

        enemyCol = FactionHelper.FactionColours[FactionHelper.Global_EnemyFactionSelection];
        playerCol = FactionHelper.FactionColours[FactionHelper.Global_PlayerFactionSelection];
        spyCol = FactionHelper.FactionColours[FactionHelper.Global_SpyFactionSelection];
        prisCol = FactionHelper.FactionColours[FactionHelper.Global_PrisonerFactionSelection];
        playerHtml = (playerCol == "Tan") ? "#d5be93" : playerCol.ToLower();//rich text format doesn't have "tan" so I have to use a hex value.
        enemyHtml = (enemyCol == "Tan") ? "#d5be93" : enemyCol.ToLower();
        spyHtml = (spyCol == "Tan") ? "#d5be93" : spyCol.ToLower();
        prisHtml = (prisCol == "Tan") ? "#d5be93" : prisCol.ToLower();

        if (!ObjectiveMarker.gameObject.TryGetComponent<MiniMapMember>(out MiniMapMember mmm))
            Debug.LogError("The objective marker for the mission needs a MiniMapMember component!");
        mmm.SetUp_MiniMapImg();

        GrenIcon.sprite = FactionSprites.grenSprites[FactionHelper.Global_PlayerFactionSelection];
        AnalogSensitivitySlider.value = PlayerPrefs.HasKey("aimSensitivity") ? PlayerPrefs.GetFloat("aimSensitivity") : DefaultAnalogSensitivity;
        ReverseXToggle.isOn = (PlayerPrefs.HasKey("reverseXToggle") ? PlayerPrefs.GetInt("reverseXToggle") : DefaultReverseXSetting) != 0; ;
        ReverseYToggle.isOn = (PlayerPrefs.HasKey("reverseYToggle") ? PlayerPrefs.GetInt("reverseYToggle") : DefaultReverseYSetting) != 0; ;
    }

    void Start()
    {
        if (PlayerPrefs.HasKey("aIAccuracy")) {
            var acc = PlayerPrefs.GetInt("aIAccuracy");
            switch (acc) {
                case 0:
                    AIAccuracy = AIAccuracySetting.Poor;
                break;
                case 1:
                    AIAccuracy = AIAccuracySetting.ModerateAccuracy;
                break;
                case 2:
                AIAccuracy = AIAccuracySetting.Deadly;
                    break;
                default:
                    Debug.LogError($"{gameObject.name}: an improper int setting was found in AIAccuracty in the PlayerPrefs.");
                break;
            }
        }

        currentlyPlayingAudio = new Dictionary<Guid, AudioSourceThatRemembersTime>();
        Reset_GameplayTimer();
    }

    private void Update() {
        NumCheckpointsReached_InspectorView = NumCheckpointsReached;
        if (!IsPaused) {
            GameplayTimer += Time.deltaTime;
            foreach (Guid id in currentlyPlayingAudio.Keys) {
                currentlyPlayingAudio[id].TimeInPlay += Time.deltaTime;
            }
        }
    }

    public void Reset_GameplayTimer() {
        GameplayTimer = 0f;
    }

    public void AdjustGlobalHealthBar(float proportion) {
        _healthBarSprite.fillAmount = proportion;
    }

    public void SetActive_MineProgressBar(bool isActivating) {
        MineProgressCanvas.SetActive(isActivating);
    }

    public void AdjustMineProgressBar(float proportion) {
        MineProgressSprite.fillAmount = proportion;
    }

    public void SetVignetteActive(bool settingActive) {
        if (!vol.profile.TryGet<Vignette>(out Vignette v)) {
            Debug.Log("Shit luck today...");
        }
        v.active = settingActive;
    }

    public void ResetZoom() {
        AimCamera.m_Lens.FieldOfView = maxAimFOV;
    }

    public void AimCam_Zoom(float input) {
        if (Mathf.Abs(input) > .05f && AimCamera.TryGetComponent<AudioSource>(out AudioSource source)) {
            if (!source.isPlaying)
                source.Play();

            var curr = AimCamera.m_Lens.FieldOfView;
            // Different controller types (mouse wheel, xbox controller) will give different input values. This enforces that the same
            // zoom distance is used regardless of controller type.
            var diff = -(input / Mathf.Abs(input)) * SingleFrameZoomDistance;
            float newVal = Mathf.Clamp((curr + diff), minAimFOV, maxAimFOV);
            AimCamera.m_Lens.FieldOfView = newVal;

            //var curr = aimCamera.m_Lens.FieldOfView;
            //var newVal = ((input / Mathf.Abs(input)) * SingleFrameZoomDistance) + curr;
            //newVal = Mathf.Clamp(newVal, minAimFOV, maxAimFOV);
            //aimCamera.m_Lens.FieldOfView = newVal;
        }
    }

    /// <summary>
    /// Activates or deactivates the cinematic camera. Also controls the canvasses for the health bar and ammo counts. 
    /// </summary>
    /// <param name="isSettingActive">Determines whether we're activating or deactiving cinematic mode.</param>
    public void SetActive_CinematicCam(bool isSettingActive) {
        _healthBarCanvas.SetActive(!isSettingActive);
        _weaponTextCanvas.SetActive(!isSettingActive);

        SwitchToFollowCamera();
        FollowCamera.enabled = !isSettingActive;
        CinematicCamera.enabled = isSettingActive;
    }

    public void CycleOrSet_PlayerFactionSelection(bool isSetting = false) {
        FactionMaterials.PlayerFactionSelection = 
            ( (isSetting) ? FactionMaterials.PlayerFactionSelection :
            ++FactionMaterials.PlayerFactionSelection ) 
            >= MaterialList.Count ? // prevent IOB errors.
                0 : 
                    FactionMaterials.PlayerFactionSelection;
        Material mat = MaterialList[FactionMaterials.PlayerFactionSelection];
        var PlyrObjs = this.ConcatenateArrays<GameObject>(PlayerObjects.ToArray(), PlayerFactionObjects.others.ToArray());
        foreach (GameObject obj in PlyrObjs) { // most objects are an empty with child objects that have renderers.
            if (obj.transform.TryGetComponent<Renderer>(out Renderer r)) {
                r.material = mat;
            }
            ChangeMaterial_ForChildObjects(obj, mat);
        }
        mat = MaterialList[FactionMaterials.EnemyFactionSelection];
        foreach (GameObject obj in EnemyObjects) {
            if (obj.transform.TryGetComponent<Renderer>(out Renderer r)) {
                r.material = mat;
            }
            ChangeMaterial_ForChildObjects(obj, mat);
        }
    }

    private void Set_DialogueBoxBackground(int faction) {
        Color c = MaterialList[faction].color;
        c.a = DialogueBoxOpacity;
        c.r /= 3f;
        c.b /= 3f;
        c.g /= 3f; // darken the background colour a little so dialogue is clearer.
        DialogueBckgrnd.color = c;
    }

    private IEnumerator Dialogue_Coroutine(string[] cards, float[] times, int faction) {
        Set_DialogueBoxBackground(faction);
        if (cards.Length != times.Length)
            Debug.LogError("The title cards and their display times must match in quantity!");
        DialogueCanvas.SetActive(true);
        for (int i = 0; i < cards.Length; i++) {
            DialogueText.text = cards[i];
            //Debug.Log($"dialogue canvas is active: {DialogueCanvas.activeSelf}");
            if (IsInCinematicMode)// This is set to off if the player skips the dialogue.
                yield return new WaitForSeconds(times[i]);
            else
                break;
        }
        Rehide_DialogueBox();
    }

    private void Rehide_DialogueBox() {
        DialogueText.text = string.Empty;
        DialogueCanvas.SetActive(false);
    }

    private IEnumerator Multifaction_Dialogue_Coroutine(string[] cards, float[] times, int[] factions) {
        int c = cards.Length, t = times.Length, f = factions.Length;
        bool isDialogueInThisShot;
        if ((c ^ t) != 0 || (t ^ f) != 0 || (c ^ f) != 0) {
            Debug.LogError("The title cards, the faction indexes, and their display times must match in quantity!");
        }
        DialogueCanvas.SetActive(true);
        for (int i = 0; i < c; i++) {
            DialogueText.text = cards[i];
            isDialogueInThisShot = !string.IsNullOrEmpty(cards[i]);
            DialogueCanvas.SetActive(isDialogueInThisShot);
            if (isDialogueInThisShot)
                Set_DialogueBoxBackground(factions[i]);
            if (IsInCinematicMode)
                yield return new WaitForSeconds(times[i]);
            else
                break;
        }
        Rehide_DialogueBox();
    }

    public void SetActive_DialogueCanvas(bool isSettingActive) {
        DialogueCanvas.SetActive(isSettingActive);
    }

    private IEnumerator FlashDialogue_Coroutine(string card, float time, int faction) {
        Set_DialogueBoxBackground(faction);
        DialogueCanvas.SetActive(true);
        DialogueText.text = card;
        yield return new WaitForSeconds(time);
        
        DialogueText.text = string.Empty;
        DialogueCanvas.SetActive(false);
    }

    /// <summary>
    /// Sets a new parent for the cinematic camera. Use a null arg if you want to clear the parent.
    /// </summary>
    /// <param name="newParent">Set this to null in order to clear the parent.</param>
    public void ChangeParent_OfCinematicCam(GameObject newParent = null) {
        CinematicCamera.transform.SetParent(newParent == null ? null : newParent.transform);
    }

    public void Run_MultiFaction_DialogueSequence(string[] cards, float[] times, int[] factions) {
        if (!DialogueCanvas.activeSelf)//prevent dialogue cards from being stacked on top of each other.
            StartCoroutine(Multifaction_Dialogue_Coroutine(cards, times, factions));
    }

    public void Run_DialogueSequence(string[] cards, float[] times, int faction) {
        if (!DialogueCanvas.activeSelf)//prevent dialogue cards from being stacked on top of each other.
            StartCoroutine(Dialogue_Coroutine(cards, times, faction));
    }

    public void Run_FlashDialogue_Sequence(string card, float time, int faction) {
        StartCoroutine(FlashDialogue_Coroutine(card, time, faction));
    }

    private IEnumerator MoveCam_Slowly(Transform cam, CameraShot shot) {
        var endPos = shot.IsRelativeToParentObject ? shot.endPos.localPosition : shot.endPos.position;
        var startPos = shot.IsRelativeToParentObject ? shot.startPos.localPosition : shot.startPos.position;
        var endRot = shot.IsRelativeToParentObject ? shot.endPos.localRotation : shot.endPos.rotation;
        var startRot = shot.IsRelativeToParentObject ? shot.startPos.localRotation : shot.startPos.rotation;
        bool isPanningShot = shot.focusObj == null;

        float duration = shot.time;
        float timeInMovement = 0f;
        while (timeInMovement < duration) {
            if (shot.IsRelativeToParentObject) {
                cam.localPosition = Vector3.Lerp(startPos, endPos, timeInMovement / duration);
                if (isPanningShot) cam.localRotation = Quaternion.Slerp(startRot, endRot, timeInMovement / duration);
            }
            else {
                cam.position = Vector3.Lerp(startPos, endPos, timeInMovement / duration);
                if (isPanningShot) cam.rotation = Quaternion.Slerp(startRot, endRot, timeInMovement / duration);
            }
            timeInMovement += Time.deltaTime;
            yield return null;// wait until next frame
        }
        if (isPanningShot) cam.rotation = endRot;
        cam.position = endPos;
        ReadyForNextCamShot = true;
    }

    public void Pause_GameTime(bool isPausing) {
        Time.timeScale = isPausing ? 0f : 1f;
        IsPaused = isPausing;
        //Debug.Log($"Game is now {(IsPausedNonStatic ? "" : "un")}paused");
        AudioListener.volume = isPausing ? 0f : PlayerPrefs.GetFloat("masterVolume");
        Pause_OrPlay_AllAudioSources(isPausing);
        Cursor.visible = IsPaused;
        Cursor.lockState = IsPaused ? CursorLockMode.None : CursorLockMode.Confined;
        if (isPausing)
            DialogueCanvas.SetActive(false);
    }

    public void ToggleOptionsMenu(bool toOptions) {
        if (toOptions)
            MenuManager.Open_OrClose_Menu(isOpenning: true, Menu.OptionsMenu, PausePanel);
        else
            MenuManager.Open_OrClose_Menu(isOpenning: true, Menu.PauseMenu, OptionsPanel);
    }

    public void TogglePauseMenu() {
        Pause_GameTime(isPausing: !IsPaused); // updates GlobalControl's IsPaused bool
        MenuManager.Open_OrClose_Menu(isOpenning: IsPaused, Menu.PauseMenu);
        _playerInteractorScript.Switch_PlayerInput_ActionMap(IsPaused ? GlobalControl.ActionMaps.UI : GlobalControl.ActionMaps.Player);
        sargePlayerInput.IsInPlayerActionMap = !IsPaused; // 'IsPaused' was flipped in Pause_GameTime(). So this'll deactivate the Player ActionMap if IsPaused is true.
    }

    private IEnumerator RunAudio_ThenDeleteReference(AudioSource src, Guid id) {
        float len = src.clip.length;
        yield return new WaitUntil(() => (src == null) || !src.isPlaying && currentlyPlayingAudio[id].TimeInPlay >= len);
        currentlyPlayingAudio.Remove(id);
    }

    public void Remember_AudioClip(AudioSource source) {
        var id = Guid.NewGuid();
        currentlyPlayingAudio.Add(id, new AudioSourceThatRemembersTime(source, 0f));
        StartCoroutine(RunAudio_ThenDeleteReference(source, id));
    }

    /// <summary>
    /// AudioSources do not continue playing when game is unpaused, because of Coroutines that run in this class.
    /// </summary>
    private void Pause_OrPlay_AllAudioSources(bool isPausing) {
        AudioSource a;
        if (currentlyPlayingAudio != null) {
            foreach (var astrt in currentlyPlayingAudio.Values) {
                if ((a = astrt.AudioSource) != null) {
                    if (isPausing)
                        a.Pause();
                    else
                        a.Play();
                }
            }
        }
    }

    /// <summary>
    /// Relocates and moves a camera.
    /// </summary>
    /// <param name="cam">The CinemachineVirtualcamera that we're touching.</param>
    /// <param name="shot">CameraShot object that holds the movement data.</param>
    public void NewShot_ForCinematicCam(CameraShot shot) {
        ReadyForNextCamShot = false;
        CinematicCamera.transform.position = shot.startPos.position;
        if (shot.focusObj != null)// for panning shots, the LookAt can be null.
            CinematicCamera.LookAt = shot.focusObj.transform;
        else
            CinematicCamera.LookAt = null;// make sure it's updated for this shot, otherwise, the cam will still have the
        // focusObj from a previous shot.
        StartCoroutine(MoveCam_Slowly(CinematicCamera.transform, shot));
    }

    private void ChangeMaterial_ForChildObjects(GameObject parent, Material mat) {
        int count = parent.transform.childCount;
        for (int i = 0; i < count; i++) {
            var childe = parent.transform.GetChild(i);
            if (childe.TryGetComponent<Renderer>(out Renderer r)) {
                if (!childe.TryGetComponent<ParticleSystem>(out _))
                    r.material = mat;
            }
        }
    }

    /// <summary>
    /// If the arg is true, GlobalControl uses Sarge's cinematic doppelganger to swap the input schemes between UI and gameplay.
    /// ASSUMES that we are in a cutscene if the arg is true, and therefore the mission succeeded.
    /// </summary>
    /// <param name="didSargeSucceed"></param>
    public void EndMission(bool didSargeSucceed, int lvlPlayed = -1) {
        if (didSargeSucceed && lvlPlayed > PlayerPrefs.GetInt("lastLvlCompleted", defaultValue: 0))
            PlayerPrefs.SetInt("lastLvlCompleted", lvlPlayed);
        PullUpEndMenu(didSargeSucceed);
        // TODO: create a menu for restarting lvl or continuing or quitting the game.
    }

    private void PullUpEndMenu(bool didSargeSucceed) {
        if (DialogueCanvas != null) DialogueCanvas.SetActive(false);// something is setting this to inactive. I'm too lazy to look for it.
        FartLeverNotification.SetActive(FartLeverFound);
        MssnRslt_DisplayText.text = didSargeSucceed ? "Mission Complete" : "Mission Failed";
        EndLvlMenu_PanelOptions.DefaultButton = didSargeSucceed ? EndLvl_NxtMssnBttn : EndLvl_RetryButton;
        EndLvl_NxtMssnBttn.interactable = didSargeSucceed;
        EndLvl_NxtMssnBttn.gameObject.SetActive(didSargeSucceed);

        if (!didSargeSucceed) {
            Navigation fromRetry = new Navigation();
            fromRetry.mode = Navigation.Mode.Explicit;
            fromRetry.selectOnUp = EndLvl_MainMenuButton;
            fromRetry.selectOnDown = EndLvl_MainMenuButton;

            Navigation fromMMButton = new Navigation();
            fromMMButton.mode = Navigation.Mode.Explicit;
            fromMMButton.selectOnUp = EndLvl_RetryButton;
            fromMMButton.selectOnDown = EndLvl_RetryButton;

            EndLvl_RetryButton.navigation = fromRetry;
            EndLvl_MainMenuButton.navigation = fromMMButton;
        }

        KillCountDisplayText.text = "Kill Count: " + KllCnt.ToString();
        string minutes = string.Format("{0:00}", (int)(GameplayTimer / 60));
        string seconds = string.Format("{0:00}", (int)(GameplayTimer % 60));
        MissionTimeDisplayText.text = "Time: " + minutes + ":" + seconds;

        Pause_GameTime(isPausing: true); // updates GlobalControl's IsPaused bool
        MenuManager.Open_OrClose_Menu(isOpenning: true, Menu.EndLvlMenu, PausePanel);
        _playerInteractorScript.Switch_PlayerInput_ActionMap(GlobalControl.ActionMaps.UI);
        // replay, exit
        // replay, exit, continue
    }

    /// <summary>
    /// Called from the UI.
    /// </summary>
    /// <param name="sceneIndex">Identifier for the level we're loading. Counting boot camp, there are 16 levels in Army Men: Sarge's Heroes.</param>
    public void GoTo_Scene(int sceneIndex) {
        StartCoroutine(LoadScene(sceneIndex));
    }

    /// <summary>
    /// Called from the UI.
    /// </summary>
    /// <param name="sceneIndex">Identifier for the level we're loading.</param>
    public void GoToScene_ResetGameplayRecords(int sceneIndex) {
        NumCheckpointsReached = 0;
        StartCoroutine(LoadScene(sceneIndex));
    }

    public void Reload_Scene() {
        StartCoroutine(LoadScene(SceneManager.GetActiveScene().buildIndex));
    }

    private IEnumerator LoadScene(int sceneIndex) {
        yield return StartCoroutine(LLL(sceneIndex));
    }

    private IEnumerator LLL(int sceneIndex) {
        Pause_GameTime(false);
        //AsyncOperation unloadOp = SceneManager.UnloadSceneAsync(SceneManager.GetActiveScene().buildIndex);
        //yield return new WaitUntil(() => (unloadOp == null || !unloadOp.isDone));
        yield return null;
        SceneManager.LoadScene(sceneIndex);
    }

    public void Set_Visibility(bool visibility, GameObject obj) {
        obj.DoAction_Recursively_OnSelf_AndChildeObjects((o) => {
            if (o.TryGetComponent<Renderer>(out Renderer r))
                r.enabled = visibility;
        });
    }

    public void SwitchToFollowCamera() {
        AimCamera.enabled = false;
        FollowCamera.enabled = true;
    }

    public void SwitchToAimCamera() {
        AimCamera.enabled = true;
        FollowCamera.enabled = false;
    }

    public void ToggleCrosshair() {
        _crosshair.enabled = !_crosshair.isActiveAndEnabled;
    }

    public void ToggleCrosshairSniping() {
        _crosshairSniping.enabled = !_crosshairSniping.isActiveAndEnabled;
    }

    /// <summary>
    /// It's possible for the player to keep the sniper crosshair on while a different weapon is equipped.
    /// </summary>
    public void ShutOff_CrosshairSniping() {
        _crosshairSniping.enabled = false;
    }

    public void SetAimCameraPos(Vector3 newPos) {
        if (AimCamera.transform.position != newPos) {
            AimCamera.transform.localPosition = newPos;
        }
    }

    public void Set_ChildRenderers_AccordingToFaction(Transform parentTransform, int faction) {
        Material mat = MaterialList[faction];
        foreach (Transform t in parentTransform) {
            if (t.gameObject.TryGetComponent<Renderer>(out Renderer r))
                r.material = mat;
        }
    }

    public void Start_OrStop_Moozik(bool isStarting) {
        audioHandler.Start_OrStop_Moozik(isStarting, DefaultMusicLoopDelay);
    }

    public void Set_CurrObjective_Name(string previous, string next) {
        ObjectivesLabel.text = "";
        if (!string.IsNullOrEmpty(previous))
            ObjectivesLabel.text += $"Previous Objective: {previous}\n";
        ObjectivesLabel.text += $"Next Objective: {next}";
    }

    public void Set_CurrObjective_Location(Vector3 newPos) {
        ObjectiveMarker.position = newPos;
    }

    public void Toggle_ObjectiveUpdateMenu(bool isPausing) {
        //Debug.Log($"Attempting to {(isPausing ? "" : "un")}pause the game.");
        if (isPausing)
            Set_DialogueBoxBackground(FactionHelper.Global_PlayerFactionSelection);

        Navigation cntbttn = new Navigation();
        cntbttn.mode = Navigation.Mode.Explicit;
        cntbttn.selectOnUp = ObjUpdate_CntBttn;
        cntbttn.selectOnDown = ObjUpdate_CntBttn;
        ObjUpdate_CntBttn.navigation = cntbttn;

        Pause_GameTime(isPausing);
        MenuManager.Open_OrClose_Menu(isOpenning: isPausing, Menu.ObjectiveUpdateMenu);
        var map = isPausing ? GlobalControl.ActionMaps.UI : GlobalControl.ActionMaps.Player;
        _playerInteractorScript.Switch_PlayerInput_ActionMap(map);
    }

    public void Set_DrowningText() {
        drowningText.gameObject.SetActive(true);
    }

    /// <summary>
    /// If this is being set to 'false', make sure you set the current ActionMap after calling this method.
    /// </summary>
    /// <param name="isGoingKino"></param>
    public void SetActive_CinematicMode(bool isGoingKino) {
        IsInCinematicMode = isGoingKino;
        if (isGoingKino) {
            _playerInteractorScript.Switch_PlayerInput_ActionMap(GlobalControl.ActionMaps.Cutscene);
        }
    }

    private void OnDestroy() {
        // does not save prefs for some reason.
        PlayerPrefs.Save();
    }
}
