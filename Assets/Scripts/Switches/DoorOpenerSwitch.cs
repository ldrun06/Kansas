using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class DoorOpenerSwitch : MonoBehaviour, IInteractible {
    public Animator DoorAnim;
    public ShowSwitchActivationAreas VisualDisplayScript;
    private int _animIDFlipSwitch;
    private int _animIDOpenDoor;
    private AudioSource doorSFX;
    private Animator switchAnim;
    private bool doorWaitingToCloseSelf;
    /// <summary>
    /// A 'static door' is one that can't be interacted with.
    /// </summary>
    private bool doorIsStatic;

    [Tooltip("This should be longer than any of the switch and door animations and transistions.")]
    [SerializeField] private float delayBeforeSelfClosing;
    [SerializeField] private LevelController lvlCtl;
    [SerializeField] private string[] functionsToCall;
    [SerializeField] private float[] delaysForEachFunction;
    [SerializeField] private Door doorScript;
    [SerializeField] private bool DoorUsesLerping;

    public bool SelfClosesAfterDelay;
    // Start is called before the first frame update
    void Start()
    {
        _animIDFlipSwitch = Animator.StringToHash("FlipSwitch");
        _animIDOpenDoor = Animator.StringToHash("OpenDoor");
        if (!DoorUsesLerping)
            DoorAnim.gameObject.TryGetComponent_LogErrorOtherwise<AudioSource>(out doorSFX, $"{DoorAnim.gameObject} needs an AudioSource component!");
        gameObject.TryGetComponent_LogErrorOtherwise<Animator>(out switchAnim, $"{gameObject.name}: I need an animator component!");
    }

    // Update is called once per frame
    void Update()
    {

    }

    public void InteractWithObject(GameObject player) {
        bool animatorsReady = false;
        if (!DoorUsesLerping)
            animatorsReady = !doorIsStatic && !doorWaitingToCloseSelf && !DoorAnim.IsInTransition(0) && !switchAnim.IsInTransition(0);
        if (DoorUsesLerping || animatorsReady) {
            Debug.Log("DoorOpenerSwitch Diags: Starting playback...");
            switchAnim.SetBool(_animIDFlipSwitch, true);
            if (!DoorUsesLerping) {
                Debug.Log("DoorOpenerSwitch Diags: door doesn't use lerping.");
                DoorAnim.SetBool(_animIDOpenDoor, true);
                doorSFX.Play();
            }
            else {
                StartCoroutine(doorScript.Open_OrClose_Door(isOpening: true));
            }

            if (SelfClosesAfterDelay) {
                StartCoroutine(Close_AfterDelay());
            }
            else {
                doorIsStatic = true;
                VisualDisplayScript.ShouldFlashingSquaresBeDeactivated = true;
            }

            if (lvlCtl != null) {
                for (int itr = 0; itr < functionsToCall.Length; itr++) {
                    lvlCtl.Invoke(functionsToCall[itr], delaysForEachFunction[itr]);
                }
            }
        }
    }

    private IEnumerator Close_AfterDelay() {
        doorWaitingToCloseSelf = true;
        yield return new WaitForSeconds(delayBeforeSelfClosing);
        DoorAnim.SetBool(_animIDOpenDoor, false);
        switchAnim.SetBool(_animIDFlipSwitch, false);
        doorSFX.Play();
        doorWaitingToCloseSelf = false;
    }
}