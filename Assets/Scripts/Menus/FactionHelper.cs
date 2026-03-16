using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

[Serializable]
public class MainMenuFactionObjects {
    public Renderer SargeBody;
    public Renderer SargePants;
    public Renderer SargeShirt;
    public Renderer SargeLeftBoot;
    public Renderer SargeRightBoot;
    public void Set_PlayerMaterials(Material mat) {
        SargeBody.material = SargePants.material = SargeLeftBoot.material = SargeRightBoot.material = SargeShirt.material = mat;
    }

    public Renderer enemySoldier;
    public Renderer rifleStock;
    public Renderer rifleHandle;
    public Renderer rifleMuzzle;
    public Renderer rifleSight;
    public void Set_EnemyMaterials(Material mat) {
        enemySoldier.material = rifleStock.material = rifleHandle.material = rifleMuzzle.material = rifleSight.material = mat;
    }

    public Image PlayButtonImage;
    public Image LvlSelButtonImage;
    public Image AIOptionsButtonImage;
    public Image GameOptionsButtonImage;
    public Image QuitButtonImage;
    public Image PlayerFactionSelectButtonImage;
    public Image EnemyFactionSelectButtonImage;

    public Image AIOptionsBackButtonImage;
    public Image GameOptionsBackButtonImage;
    public Image PlayerFactionSelectBackButtonImage;
    public Image EnemyFactionSelectBackButtonImage;
    public Image LoadGameButtonImage;
    public Image LvlSelBackButtonImage;
    public void Set_PlayerFaction_OnButtons(Color newColour) {
        PlayButtonImage.color = LvlSelButtonImage.color = AIOptionsButtonImage.color = GameOptionsButtonImage.color = QuitButtonImage.color = PlayerFactionSelectButtonImage.color =
            EnemyFactionSelectButtonImage.color = AIOptionsBackButtonImage.color = GameOptionsBackButtonImage.color = PlayerFactionSelectBackButtonImage.color =
            EnemyFactionSelectBackButtonImage.color = LoadGameButtonImage.color = LvlSelBackButtonImage.color = newColour;
    }
}

public class FactionHelper : MonoBehaviour
{
    public MainMenuFactionObjects factionObjects;
    public FactionMaterials FactionMaterials;
    public List<Material> MaterialList;

    [Tooltip("For selecting the Player's faction.")]
    public Dropdown playerFactionDropDown;
    [Tooltip("For selecting the enemy faction.")]
    public Dropdown enemyFactionDropDown;

    [Tooltip("Sprites representing the official Army Men factions that are supported by this game.")]
    public Sprite[] FlagSprites;
    public Texture[] FlagTextures;
    public SkinnedMeshRenderer wavingFlagRenderer;
    public Button playButton;

    public string[] Factions;

    public TextMeshProUGUI yourFactionIs;
    public TextMeshProUGUI yourEnemyFactionIs;
    public TextMeshProUGUI playerWarningText;
    public TextMeshProUGUI enemyWarningText;
    public TextMeshProUGUI playButtonWarningText;
    public int playerFactionSelection;
    public int enemyFactionSelection;
    // for sending between scenes. Initialized using values in the Editor.
    public static int Global_PlayerFactionSelection;
    public static int Global_EnemyFactionSelection;
    public static int Global_SpyFactionSelection;
    public static int Global_PrisonerFactionSelection;
    public static string[] FactionColours = new string[] {
        "Tan",
        "Green",
        "Red",
        "Blue",
        "Grey"
    };
    public static List<Color> UnityEngineColours = new List<Color>() {
        Color.yellow,
        Color.green,
        Color.red,
        Color.blue,
        Color.grey
    };
    public static string[] FactionNames = new string[] {
        "Tan Republic",
        "Green Nation",
        "Red Republic",
        "Blue Nation",
        "Grey Nation"
    };

    private const string _sameFactionWarning = "The Player and Enemy factions are currently set the same. You'll need to change one of them, or the gameplay will make no sense.";
    private const string _playButtonWarning = "Your faction and the enemy's cannot match!";

    private void Start() {
        MaterialList = new List<Material>() {
            FactionMaterials.TanRepublic,
            FactionMaterials.GreenNation,
            FactionMaterials.RedRepublic,
            FactionMaterials.BlueNation,
            FactionMaterials.GreyNation
        };
        Factions = new string[] {"Tan Republic",
        "Green Nation",
        "Red Republic",
        "Blue Nation",
        "Grey Nation"};
        playerFactionDropDown.ClearOptions();
        enemyFactionDropDown.ClearOptions();
        List<Dropdown.OptionData> flagItems = new List<Dropdown.OptionData>();
        foreach (var flag in FlagSprites) {
            var flagOption = new Dropdown.OptionData(flag.name, flag);
            flagItems.Add(flagOption);
        }
        playerFactionDropDown.AddOptions(flagItems);
        playerFactionDropDown.value = Global_PlayerFactionSelection;
        enemyFactionDropDown.AddOptions(flagItems);
        if (Global_EnemyFactionSelection == Global_PlayerFactionSelection)
            Global_EnemyFactionSelection = enemyFactionSelection = (Global_EnemyFactionSelection + 1) % Factions.Length;
        Global_SpyFactionSelection = 3; // In the original game, the spies are Blue.
        Global_PrisonerFactionSelection = 4; // in original, the prisoners are Grey.
        enemyFactionDropDown.value = enemyFactionSelection;
        wavingFlagRenderer.material.mainTexture = FlagTextures[Global_PlayerFactionSelection];
        factionObjects.Set_PlayerMaterials(MaterialList[Global_PlayerFactionSelection]);
        factionObjects.Set_PlayerFaction_OnButtons(MaterialList[Global_PlayerFactionSelection].color);
        factionObjects.Set_EnemyMaterials(MaterialList[Global_EnemyFactionSelection]);
        Update_EnemyFaction();
    }

    private void Update() {
        if (enemyFactionSelection != enemyFactionDropDown.value) {
            Update_EnemyFaction();
        }
        if (playerFactionSelection == enemyFactionSelection) {//warn player and disable play button
            playButton.interactable = false;
            playerWarningText.text = _sameFactionWarning;
            enemyWarningText.text = _sameFactionWarning;
            playButtonWarningText.text = _playButtonWarning;
        } // re-enable gameplay if player fixed issue
        else if (!string.IsNullOrEmpty(playerWarningText.text) || !string.IsNullOrEmpty(enemyWarningText.text)) {
            playButton.interactable = true;
            playerWarningText.text = string.Empty;
            enemyWarningText.text = string.Empty;
            playButtonWarningText.text = string.Empty;
        }
    }

    /// <summary>
    /// Called from a Unity message.
    /// </summary>
    public void Update_PlayerFaction() {
        playerFactionSelection = playerFactionDropDown.value;
        Global_PlayerFactionSelection = playerFactionSelection;
        wavingFlagRenderer.material.mainTexture = FlagTextures[Global_PlayerFactionSelection];
        yourFactionIs.text = $"Your faction is: {Factions[playerFactionSelection]}.";
        factionObjects.Set_PlayerMaterials(MaterialList[Global_PlayerFactionSelection]);
        factionObjects.Set_PlayerFaction_OnButtons(MaterialList[Global_PlayerFactionSelection].color);
        Global_PrisonerFactionSelection = Determine_PrisonerFaction();
        Global_SpyFactionSelection = Determine_SpyFaction();
    }

    private void Update_EnemyFaction() {
        enemyFactionSelection = enemyFactionDropDown.value;
        Global_EnemyFactionSelection = enemyFactionSelection;
        yourEnemyFactionIs.text = $"Your enemy is: {Factions[enemyFactionSelection]}.";
        factionObjects.Set_EnemyMaterials(MaterialList[Global_EnemyFactionSelection]);
        Global_PrisonerFactionSelection = Determine_PrisonerFaction();
        Global_SpyFactionSelection = Determine_SpyFaction();
    }

    private int Determine_SpyFaction() {
        int pl = Global_PlayerFactionSelection;
        int en = Global_EnemyFactionSelection;
        int pr = Global_PrisonerFactionSelection;
        for (int i = 0; i < 5; i++) {
            if (i != pl && i != en && i != pr)
                return i;
        }
        Debug.LogError($"An issue with the Spy selection algorithm...");
        return 0;
    }

    private int Determine_PrisonerFaction() {
        int pl = Global_PlayerFactionSelection;
        int en = Global_EnemyFactionSelection;
        int sp = Global_SpyFactionSelection;
        for (int i = 0; i < 5; i++) {
            if (i != pl && i != en && i != sp)
                return i;
        }
        Debug.LogError($"An issue with the Prisoner selection algorithm...");
        return 0;
    }
}
