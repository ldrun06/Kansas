using Cinemachine;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenu : MonoBehaviour
{
    public Canvas mainMenu;
    public Canvas OptionsMenu;
    public Button playButton;
    public int SceneIndexToLoad;

    [SerializeField] private GameObject LvlSelectTooltip;

    public CinemachineVirtualCamera stillCamera;
    public CinemachineVirtualCamera zoomInCamera;
    public CinemachineVirtualCamera enemySideCamera;
    public CinemachineVirtualCamera lvlSelCamera;

    public Animator _sargeAnim;
    private int _animIDSalute;
    private float saluteAnimLength;

    private void OnEnable() {
        playButton.Select();
    }

    private void Start() {
        bool firstTimePlaying = !PlayerPrefs.HasKey("lastLvlCompleted");
        if (firstTimePlaying)
            PlayerPrefs.SetInt("lastLvlCompleted", 1); // so he can try the Attack lvl, first
        LvlSelectTooltip.SetActive(firstTimePlaying);
        GlobalControl.CurrentLvl = PlayerPrefs.GetInt("lastLvlCompleted") + 1;

        _animIDSalute = Animator.StringToHash("GameStarting");
        AnimationClip[] clips = _sargeAnim.runtimeAnimatorController.animationClips;
        foreach (AnimationClip ac in clips) {
            if (string.Compare(ac.name, "salute-modified", System.StringComparison.OrdinalIgnoreCase) == 0)
                saluteAnimLength = ac.length;
        }
        Time.timeScale = 1f;// If we got here from the pause menu, we need to re-set the timeScale.
    }

    public void Play() {
        _sargeAnim.SetTrigger(_animIDSalute);
        ZoomToSarge();
        Invoke("LoadScene", saluteAnimLength);
    }

    /// <summary>
    /// Encapsulated here so I can call it with a delay.
    /// </summary>
    private void LoadScene() {
        SceneManager.LoadSceneAsync(GlobalControl.CurrentLvl);
    }

    private void ZoomToSarge() {
        stillCamera.enabled = false;
        zoomInCamera.enabled = true;
    }

    public void Set_EnemyFactionView(bool isViewingEnemy) {
        stillCamera.enabled = !isViewingEnemy;
        enemySideCamera.enabled = isViewingEnemy;
    }

    public void Set_LvlSelView(bool isViewingLvlSel) {
        stillCamera.enabled = !isViewingLvlSel;
        lvlSelCamera.enabled = isViewingLvlSel;
    }

    public void Quit() {
        Application.Quit();
        Debug.Log("Player has hit the quit button from the main menu.");
    }
}
