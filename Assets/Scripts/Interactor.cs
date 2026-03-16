using StarterAssets;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Animations.Rigging;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class Interactor : MonoBehaviour {

    private Action<InputAction.CallbackContext> interactAction;
    private PlayerInput _playerInput;
    private Animator _animator;
    [SerializeField] public IInteractible _interactWithMe;
    private InputAction _inputAction;
    private InputAction _pauseAction;
    private InputAction _unPauseAction;
    private InputAction _interruptAction;
    [SerializeField] private GlobalControl _globalControl;
    private bool actionIsSet;
    private bool _isInteractingWithSomething;
    public SwitchTrigger.TriggerDir _dir;
    private int _animIDIsUsingSwitch;
    private Transform _triggerTransform;

    public TwoBoneIKConstraint leftHandConstraint;
    [SerializeField] public IStartCutscene CutsceneController;
    public int CutsceneID;
    private RigBuilder rigBuilder;
    private ThirdPersonController controller;
    private StarterAssetsInputs _input;

    public SwitchTrigger.TriggerDir Dir {
        get { return _dir; }
        set { _dir = value; }
    }
    public IInteractible InteractWithMe {
        get { return _interactWithMe; }
        set { _interactWithMe = value; }
    }

    public bool IsInteractingWithSomething {
        get { return _isInteractingWithSomething; }
        set { _isInteractingWithSomething = value; }
    }

    public Transform TriggerTransform {
        get { return _triggerTransform; }
        set { _triggerTransform = value; }
    }

    
    void Awake()
    {
        interactAction = (context) => {
            if (_interactWithMe != null) _interactWithMe.InteractWithObject(gameObject);
        };
        if (!TryGetComponent<StarterAssetsInputs>(out _input))
            Debug.LogError($"{gameObject.name}: I need a StarterAssetsInput component!");
        controller = GetComponent<ThirdPersonController>();
        _animator = GetComponent<Animator>();
        rigBuilder = GetComponent<RigBuilder>();
        _animIDIsUsingSwitch = Animator.StringToHash("IsUsingSwitch");
        _isInteractingWithSomething = false;
        _interactWithMe = null;
        _playerInput = GetComponent<PlayerInput>();
        _inputAction = _playerInput.actions.FindAction("Action", true);
        _interruptAction = _playerInput.actions.FindAction("Interrupt", true);
        actionIsSet = false;
        //Debug.Log($"Interactor start method: Current map: {_playerInput.currentActionMap}");
        _pauseAction = _playerInput.actions.FindAction("Pause", true);
        _pauseAction.performed += SetToggle;
        _unPauseAction = _playerInput.actions.FindAction("Unpause", true);
        _unPauseAction.performed += SetToggle;
    }

    // Update is called once per frame
    void Update() {
        if (controller == null || controller.isProne || controller.isCrouched)
            return;
        if (!actionIsSet && _interactWithMe != null) {
            //Debug.Log($"{gameObject.name}: _inputAction is: {(_inputAction == null ? "null" : "non-null")},  _interactWithMe is: {(_interactWithMe == null ? "null" : "non-null")}");
            _inputAction.performed += interactAction;
            _inputAction.performed += StartInteractingWithSwitch;
            actionIsSet = true;
        }
        if (_isInteractingWithSomething) {
                if (leftHandConstraint.weight > 0f)
                    //DisableLeftHandIKPrivate();
            
            if (IsInteractingAnimDone()) {
                _isInteractingWithSomething = false;
                //EnableLeftHandIKPrivate();
            }
        }
        if (_globalControl.IsInCinematicMode && _input.interrupt) {
            _input.interrupt = false; // wish I knew how to set this to unset itself after one frame.
            CutsceneController.End_Cutscene(CutsceneID);
        }
    }

    private void ReorientPlayer() {
        // re-orients the player so that his switch animation makes sense.
        transform.SetPositionAndRotation(_triggerTransform.position, _triggerTransform.rotation);
    }

    public void ClearInputAction() {
        _inputAction.performed -= interactAction;
        _inputAction.performed -= StartInteractingWithSwitch;
        _interactWithMe = null;
        actionIsSet = false;
    }

    public void StartInteractingWithSwitch(InputAction.CallbackContext context) {
        ReorientPlayer();
        _isInteractingWithSomething = true;
        _animator.SetInteger(_animIDIsUsingSwitch, (int) _dir);
    }

    private bool IsInteractingAnimDone() {
        AnimatorStateInfo animStateInfo = _animator.GetCurrentAnimatorStateInfo(0);
        var nTime = animStateInfo.normalizedTime;
        if (animStateInfo.IsName("activate-switch-to-left") ||
            animStateInfo.IsName("activate-switch-in-front") ||
            animStateInfo.IsName("activate-switch-to-right")) {
            //Debug.Log("Correct animation state detected.");
            if (nTime > .9f) {
                _animator.SetInteger(_animIDIsUsingSwitch, (int)SwitchTrigger.TriggerDir.None);
                //Debug.Log("Logging the end of the switch anim...");
                return true;
            }
        }
        return false;
    }

    private void DisableLeftHandIKPrivate() {
        _animator.enabled = false;
        //Debug.Log("Attempting to disable...\n" + 
            //"weight: " + leftHandConstraint.weight);
        // this has to be done in the Update() method, and not in an Animation Event.
        // And oddly enough, I can't set the constraint to 0, and
        // setting it to .9 has the same effect as if it were being set to 0.
        leftHandConstraint.weight = 0.9f;
        leftHandConstraint.data.targetPositionWeight = 0.9f;
        leftHandConstraint.data.targetRotationWeight = 0.9f;

        _animator.enabled = true;
        rigBuilder.Build();
        //Debug.Log("Done. weight: " + leftHandConstraint.weight);
    }

    private void EnableLeftHandIKPrivate() {
        _animator.enabled = false;

        leftHandConstraint.weight = 1f;
        leftHandConstraint.data.targetPositionWeight = 1f;
        leftHandConstraint.data.targetRotationWeight = 1f;

        _animator.enabled = true;
        rigBuilder.Build();
        //Debug.Log("Attempting to enable");
    }

    /// <summary>
    /// ASSUMES only three action maps are needed for the player. Also makes assumptions about their names. 'UI', 'Player', 'Cutscene'.
    /// </summary>
    public void Switch_PlayerInput_ActionMap(GlobalControl.ActionMaps map) {
        if (string.Compare(map.ToString(), "Player", System.StringComparison.OrdinalIgnoreCase) == 0)
            _input.IsInPlayerActionMap = true;
        else
            _input.IsInPlayerActionMap = false;
        if (_playerInput == null)
            Debug.LogError($"{gameObject.name}: my 'PlayerInput' component is missing or disabled, or otherwise is returning null.");
        else if (_playerInput.currentActionMap == null)
            Debug.LogError($"{gameObject.name}: my 'PlayerInput''s CurrentActionMap property is missing or disabled, or otherwise is returning null.");
        _playerInput.SwitchCurrentActionMap(map.ToString());
    }

    /// <summary>
    /// Sets the current object's interactor's input action map.
    /// </summary>
    /// <param name="name">The name of the map, such as "UI" or "Player".</param>
    public void Set_PlayerInput_ActionMap(GlobalControl.ActionMaps map) {
        _playerInput.SwitchCurrentActionMap(map.ToString());
    }

    private void SetToggle(InputAction.CallbackContext context) {
        _globalControl.TogglePauseMenu();
    }

    private void OnDestroy() {
        if (_pauseAction != null)
            _pauseAction.performed -= SetToggle;
        if (_unPauseAction != null)
            _unPauseAction.performed -= SetToggle;
    }
}
