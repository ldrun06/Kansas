using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class AIOptionsMenu : MonoBehaviour
{
    private const int aIDefaultDifficulty = 1;// medium difficulty for all three AI settings
    public TextMeshProUGUI poor;
    public TextMeshProUGUI moderateAim;
    public TextMeshProUGUI hard;
    public Slider enemyAccuracySlider;

    public TextMeshProUGUI slow;
    public TextMeshProUGUI moderateSpeed;
    public TextMeshProUGUI quick;
    public Slider enemySpeedSlider;

    public TextMeshProUGUI low;
    public TextMeshProUGUI medium;
    public TextMeshProUGUI high;
    public Slider enemyHealthSlider;

    private TextMeshProUGUI[] enemyAccuracyLabels;
    private TextMeshProUGUI[] enemySpeedLabels;
    private TextMeshProUGUI[] enemyHealthLabels;

    private void Start() {
        if (!PlayerPrefs.HasKey("aIAccuracy")) {
            PlayerPrefs.SetInt("aIAccuracy", aIDefaultDifficulty);
        }
        if (!PlayerPrefs.HasKey("aIReactionSpeed")) {
            PlayerPrefs.SetInt("aIReactionSpeed", aIDefaultDifficulty);
        }
        if (!PlayerPrefs.HasKey("aIHealth")) {
            PlayerPrefs.SetInt("aIHealth", aIDefaultDifficulty);
        }

        enemyAccuracyLabels = new TextMeshProUGUI[] {
            poor,
            moderateAim,
            hard
        };
        GlobalControl.AIAccuracy = (GlobalControl.AIAccuracySetting)PlayerPrefs.GetInt("aIAccuracy");
        enemyAccuracySlider.value = (int) GlobalControl.AIAccuracy;
        Set_Labels(enemyAccuracyLabels, (int)GlobalControl.AIAccuracy);

        enemySpeedLabels = new TextMeshProUGUI[] {
            slow,
            moderateSpeed,
            quick
        };
        GlobalControl.AISpeed = (GlobalControl.AISpeedSetting)PlayerPrefs.GetInt("aIReactionSpeed");
        enemySpeedSlider.value = (int) GlobalControl.AISpeed;
        Set_Labels(enemySpeedLabels, (int)GlobalControl.AISpeed);

        enemyHealthLabels = new TextMeshProUGUI[] {
            low,
            medium,
            high
        };
        GlobalControl.AIHealth = (GlobalControl.AIHealthSetting) PlayerPrefs.GetInt("aIHealth");
        enemyHealthSlider.value = (int)GlobalControl.AIHealth;
        Set_Labels(enemyHealthLabels, (int)GlobalControl.AIHealth);
    }

    private void Set_Labels(TextMeshProUGUI[] labels, int goal) {
        for (int i = 0; i < labels.Length; i++) {
            labels[i].enabled = goal == i ? true : false;
        }
    }

    public void Adjust_AIAccuracy() {
        GlobalControl.AIAccuracy = (GlobalControl.AIAccuracySetting) enemyAccuracySlider.value;
        PlayerPrefs.SetInt("aIAccuracy", (int) enemyAccuracySlider.value);
        Set_Labels(enemyAccuracyLabels, (int) GlobalControl.AIAccuracy);
    }

    public void Adjust_AISpeed() {
        GlobalControl.AISpeed = (GlobalControl.AISpeedSetting) enemySpeedSlider.value;
        PlayerPrefs.SetInt("aIReactionSpeed", (int) enemySpeedSlider.value);
        Set_Labels(enemySpeedLabels, (int)GlobalControl.AISpeed);
    }

    public void Adjust_AIHealth() {
        GlobalControl.AIHealth = (GlobalControl.AIHealthSetting) enemyHealthSlider.value;
        PlayerPrefs.SetInt("aIHealth", (int) enemyHealthSlider.value);
        Set_Labels(enemyHealthLabels, (int)GlobalControl.AIHealth);
    }

    private void OnDestroy() {
        PlayerPrefs.Save();
    }
}
