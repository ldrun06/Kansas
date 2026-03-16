using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Windows;
using StarterAssets;
using UnityEngine.InputSystem;
using UnityEngine.Animations.Rigging;
using UnityEngine.AI;
using System.IO;

[Tooltip("This Behaviour is meant to be different if the gameobject's name ends with \"_Unarmed\"")]
public class SargeCinematic : MonoBehaviour {

    private RigBuilder rigBuilder;
    private NavMeshAgent nma;
    private Animator anim;
    private RadioPackActions radioPackActions;
    [Tooltip("I later redid the Cinematic Sarge object, merging his rifle with the body mesh to make the animations easier.\n" +
        "This bool is for the script's backward compatibility with the previous Cinematic Sarge object.")]
    [SerializeField] private bool needsIKConstraint;
    [Tooltip("I later redid the Cinematic Sarge object, merging his rifle with the body mesh to make the animations easier.\n" +
        "This bool is for the script's backward compatibility with the previous Cinematic Sarge object.")]
    [SerializeField] private bool hasSeparateRifleObject;
    [SerializeField] private TwoBoneIKConstraint leftHandConstraint;
    [SerializeField] private MultiAimConstraint faceForwardWhileAiming;
    [SerializeField] private GameObject RadioPack;
    [SerializeField] private GameObject RadioReceiver;
    [SerializeField] private AudioClip[] FootstepAudioClips;
    [SerializeField] [Range(0, 1)] private float FootstepAudioVolume = 0.5f;
    [SerializeField] private AudioClip SargeGrunt;// needed for intro sequence, when Sarge falls out of bed.

    public GlobalControl GlobalControl;
    public GameObject SargesRifle { get; set; }
    public bool TheLevelIsDone;

    private void Awake() {
        if (!gameObject.name.Contains("Unarmed")) {
            if (!TryGetComponent<RadioPackActions>(out radioPackActions))
                Debug.LogError($"{gameObject.name}: The cinematic doppelganger of Sarge needs a RadioPackActions component!");
            if (!TryGetComponent<NavMeshAgent>(out nma))
                Debug.LogError($"{gameObject.name}: The cinematic doppelganger of Sarge needs a NavMeshAgent component!");
            if (needsIKConstraint && !TryGetComponent<RigBuilder>(out rigBuilder))
                Debug.LogError($"{gameObject.name}: The cinematic doppelganger of Sarge needs a RigBuilder component!");
            if (!TryGetComponent<Animator>(out anim))
                Debug.LogError($"{gameObject.name}: The cinematic doppelganger of Sarge needs an animator component!");
        }
    }

    private void Start() {
    }

    private void OnFootstep(AnimationEvent animationEvent) {
        if (animationEvent.animatorClipInfo.weight > 0.5f) {
            if (FootstepAudioClips.Length > 0) {
                var index = Random.Range(0, FootstepAudioClips.Length);
                AudioSource.PlayClipAtPoint(FootstepAudioClips[index], transform.position, FootstepAudioVolume);
            }
        }
    }

    public bool IsDoneWithRadio {
        get { return radioPackActions.IsDoneWithRadio; }
        set { radioPackActions.IsDoneWithRadio = value; }
    }

    private void Activate_RadioPack_AnimEvent(AnimationEvent ev) {
        radioPackActions.SetActive_RadioPack(ev.intParameter == 1);
    }

    private void Activate_RadioReceiver_AnimEvent(AnimationEvent ev) {
        radioPackActions.GrabOrPutAway_RadioReceiver(ev.intParameter == 1);
    }

    private void Set_AnimSpped(AnimationEvent animationEvent) {
        float spd = animationEvent.floatParameter;
        anim.speed = spd;
    }

    public void SetActive_RadioPackAndReceiver(bool isSettingActive) {
        RadioPack.SetActive(isSettingActive);
        RadioReceiver.SetActive(isSettingActive);
    }

    public void SetActive_NavMeshAgent(bool isSettingActive) {
        nma.enabled = isSettingActive;
    }

    public void SetActive_SargesRifle(bool isSettingActive) {
        if (hasSeparateRifleObject && SargesRifle != null)
            SargesRifle.SetActive(isSettingActive);
    }

    public void SetActive_AnimationRig(bool isSettingActive, int layer) {
        if (needsIKConstraint) {
            rigBuilder.layers[layer].active = isSettingActive;
        }
    }

    public void SetActive_RifleAimConstraints(bool isSettingActive) {
        // theoretically should work, but doesn't for an unknown reason.
        if (needsIKConstraint) {// prevents null refs if the IK constraint is not set
            anim.enabled = false;
            faceForwardWhileAiming.enabled = isSettingActive;
            leftHandConstraint.enabled = isSettingActive;
            rigBuilder.Build();
            anim.enabled = false;
        }
    }

    public void Lerp_SargeCinematic_ToNextSpot(Vector3 nextSpot, bool doesHeReappear) {
        StartCoroutine(this.Invisibly_Lerp_Transform_ToAnother_Spot_WithOptionalAction(nextSpot, transform, 1f, doesHeReappear));
    }
    public void OnLand() {
        AudioSource.PlayClipAtPoint(FootstepAudioClips[Random.Range(0, FootstepAudioClips.Length)], transform.position, FootstepAudioVolume);
    }

    public void OnThud() {
        gameObject.TryGetComponent_LogErrorOtherwise<AudioSource>(out AudioSource thudSFX,
            $"{gameObject.name}: I need an AudioSource for my thud SFX!");
        thudSFX.Play();
    }
}
