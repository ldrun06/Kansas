using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// This Monobehaviour is only meant to be active at certain times, such as when a character is panicking
/// from being on fire.
/// </summary>
public class CharControllerGravity : MonoBehaviour {

    [Tooltip("What layers the character uses as ground")]
    public LayerMask GroundLayers;
    [Tooltip("The character uses his own gravity value. The engine default is -9.81f.")]
    public float Gravity = -.5f;
    [SerializeField] private float groundedOffset = -.05f;
    [SerializeField] private float groundedRadius = .3f;
    [SerializeField] private AudioClip[] FootstepAudioClips;
    [SerializeField][Range(0, 1)] private float FootstepAudioVolume = 0.5f;
    public bool Grounded;
    private CharacterController _cont;
    public Vector3 vel;

    public float GroundedRadius { get => groundedRadius; set => groundedRadius = value; }
    public float GroundedOffset { get => groundedOffset; set => groundedOffset = value; }

    private void Start() {
        vel = Vector3.zero;
        _cont = GetComponent<CharacterController>();
    }

    private void Update() {
        Grounded = Check_IsGrounded();
        if (!Grounded) {
            vel.y = Mathf.Clamp(vel.y + Gravity * Time.deltaTime, -15f, 0f);
            _cont.Move(vel);
        }
        else {
            vel = Vector3.zero;
        }
    }

    private bool Check_IsGrounded() {
        Vector3 spherePosition = new Vector3(transform.position.x, transform.position.y - groundedOffset,
                transform.position.z);
        var a = Physics.CheckSphere(spherePosition, groundedRadius, GroundLayers,
            QueryTriggerInteraction.Ignore);
        //if (!a)
        //    Debug.Log(gameObject.name + ": spherePosition: " + spherePosition + "\n" +
        //        "my layer: " + LayerMask.LayerToName(gameObject.layer));
        return a;
    }

    private void OnDrawGizmosSelected() {
        Color transparentGreen = new Color(0.0f, 1.0f, 0.0f, 0.35f);
        // when selected, draw a gizmo in the position of, and matching radius of, the grounded collider
        Gizmos.color = transparentGreen;
        Gizmos.DrawSphere(
            new Vector3(transform.position.x, transform.position.y - groundedOffset, transform.position.z),
            groundedRadius);
    }

    /// <summary>
    /// Apparently you'll still get an 'AnimationEvent has no receiver' error if this method is present, and the Monobehaviour
    /// is present, but the method is empty. So I copied the contents of OnFootstep() from the SargeCinematic script.
    /// </summary>
    /// <param name="animationEvent"></param>
    private void OnFootstep(AnimationEvent animationEvent) {
        if (animationEvent.animatorClipInfo.weight > 0.5f) {
            if (FootstepAudioClips.Length > 0) {
                var index = Random.Range(0, FootstepAudioClips.Length);
                AudioSource.PlayClipAtPoint(FootstepAudioClips[index], transform.position, FootstepAudioVolume);
            }
        }
    }
}
