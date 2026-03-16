using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GameOptions : MonoBehaviour
{
    public Slider MstrVolumeSlider;
    void Awake() {
        MstrVolumeSlider.value = SoundManager.Global_MstrVolume;
    }

    private void OnDestroy() {
        PlayerPrefs.Save();
    }
}
