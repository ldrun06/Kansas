using System;
using UnityEngine;

public class FartLever : MonoBehaviour, IInteractible
{
    public GlobalControl GlobalControl;
    public ShowSwitchActivationAreas VisualDisplayScript;
    private int _animIDFlipSwitch;
    public Interactor SargesInteractor;
    // Start is called before the first frame update
    void Start() {
        _animIDFlipSwitch = Animator.StringToHash("FlipSwitch");
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void InteractWithObject(GameObject player) {
        try {
            Debug.Log("Starting playback...");
            GetComponent<Animator>().SetBool(_animIDFlipSwitch, true);
            GlobalControl.FartLeverFound = true;
            gameObject.TryGetComponent_LogErrorOtherwise<AudioSource>(out AudioSource sourceOfFart, "This lever needs an audio source in order to play the sound.");
            sourceOfFart.Play();
            VisualDisplayScript.ShouldFlashingSquaresBeDeactivated = true;
            SargesInteractor.ClearInputAction();

        } catch(NullReferenceException e) { // it's very strange, but this try-catch block does not catch the mysterious nullref that occurs when 'interact' is
            // pressed outside of an action area.
            Debug.Log($"{gameObject.name}: Nullref caught while running InteractWithObject(). Msg: {e.Message}");
        }
    }
}
