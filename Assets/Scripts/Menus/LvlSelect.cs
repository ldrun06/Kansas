using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class LvlSelect : MonoBehaviour
{
    public TMP_Dropdown LvlSel;
    void Start() {
        LvlSel.ClearOptions();
        List<TMP_Dropdown.OptionData> lvlItems = new List<TMP_Dropdown.OptionData>();
        int lvlsToShow = PlayerPrefs.GetInt("lastLvlCompleted");// should have been set when main menu is first loaded, if not already.
        if (lvlsToShow > 15) // player finished the game, let's not cause an IndexOutOfBounds exception.
            lvlsToShow--;
        for (int i = 0; i <= lvlsToShow; i++){
            string lvl = GlobalControl.Levels[i];
            var lvlOption = new TMP_Dropdown.OptionData(lvl);
            lvlItems.Add(lvlOption);
        }
        LvlSel.AddOptions(lvlItems);
        LvlSel.value = PlayerPrefs.GetInt("lastLvlCompleted");
    }

    // Update is called once per frame
    void Update()
    {
        Debug.Log($"LvlSel.value is {LvlSel.value}");
        GlobalControl.CurrentLvl = LvlSel.value + 1; // The main menu is the '0th' level.
    }
}
