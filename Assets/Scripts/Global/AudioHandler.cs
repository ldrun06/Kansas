using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class AudioHandler : MonoBehaviour {
    private float maxMusicVolLvl;
    private const float defaultMusicVolumeLvl = 20f;
    private const float defaultMstrVolLvl = .8f;
    private AudioSource musicForThisScene;
    public Slider musicVolumeSlider;
    public float DelayBetweenReplays;
    public bool IsStopping;
    public Slider MstrVolumeSlider;

    private Coroutine moozikCoroutine;

    private void Awake() {
        musicForThisScene = GetComponent<AudioSource>();
    }
    // Start is called before the first frame update
    void Start() {
        // If I don't initialize this
        if (!PlayerPrefs.HasKey("masterVolume"))
            PlayerPrefs.SetFloat("masterVolume", defaultMstrVolLvl);
        SoundManager.Global_MstrVolume = PlayerPrefs.GetFloat("masterVolume");
        AudioListener.volume = SoundManager.Global_MstrVolume;

        if (!PlayerPrefs.HasKey("musicVolume"))
            PlayerPrefs.SetFloat("musicVolume", defaultMusicVolumeLvl);
        SoundManager.Global_MusicVolume = PlayerPrefs.GetFloat("musicVolume");
        musicVolumeSlider.value = SoundManager.Global_MusicVolume;
        maxMusicVolLvl = musicVolumeSlider.maxValue;
        musicForThisScene.volume = SoundManager.Global_MusicVolume / maxMusicVolLvl;
    }

    public void Adjust_MusicVol() {
        var newVal = musicVolumeSlider.value;
        PlayerPrefs.SetFloat("musicVolume", newVal);
        SoundManager.Global_MusicVolume = newVal;
        musicForThisScene.volume = newVal / maxMusicVolLvl;
    }

    public void Adjust_MstrVolume() {
        SoundManager.Global_MstrVolume = MstrVolumeSlider.value;
        AudioListener.volume = SoundManager.Global_MstrVolume;
        PlayerPrefs.SetFloat("masterVolume", SoundManager.Global_MstrVolume);
    }

    private void OnDestroy() {
        PlayerPrefs.Save();
    }

    private IEnumerator MusicPlaying_Coroutine() {
        while (!IsStopping) {
            //Debug.Log("at the beginning of loop for coroutine");
            musicForThisScene.Play();
            yield return new WaitForSeconds(musicForThisScene.clip.length);
            musicForThisScene.Stop();
            // wait for the delay before replaying.
            yield return new WaitForSeconds(DelayBetweenReplays);
        }
       // Debug.Log("reached the point where it should have stopped.");
        musicForThisScene.Stop();
        IsStopping = false;
    }

    public void Start_OrStop_Moozik(bool isStarting, float delayBetweenReplays) {
        if (isStarting) {
            IsStopping = false;
            DelayBetweenReplays = delayBetweenReplays;
            if (moozikCoroutine != null) {
                StopCoroutine(moozikCoroutine);
            }
            moozikCoroutine = StartCoroutine(MusicPlaying_Coroutine());
        }
        else {
            musicForThisScene.Stop();
            if (moozikCoroutine != null)
                StopCoroutine(moozikCoroutine);
            IsStopping = true;
        }
    }

    public void Change_MoozikClip(AudioClip newClip) {
        musicForThisScene.clip = newClip;
    }
}