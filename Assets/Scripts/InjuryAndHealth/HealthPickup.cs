using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HealthPickup : MonoBehaviour, IInteractible, IAffectCharacterHealth {
    [SerializeField] private GlobalControl _globalControl;
    [SerializeField] private float amtHealthAdded;
    AudioSource _audio;
    private Health _playerHealth;

    public float AmountedHealthAffected { get => amtHealthAdded; set => amtHealthAdded = value; }

    private void Start() {
        _audio = GetComponent<AudioSource>();
    }

    public void InteractWithObject(GameObject other) {
        _playerHealth.AdjustHealth(amtHealthAdded);
    }

    private void OnTriggerEnter(Collider other) {
        if (other.gameObject.layer == LayerMask.NameToLayer("Player") &&
            other.gameObject.TryGetComponent<Health>(out _playerHealth) && 
            _playerHealth.CurrHealth < _playerHealth.MaxHealth) {

            GetComponent<Collider>().enabled = false;
            if (TryGetComponent<Renderer>(out Renderer r)) // so it immediately disappears.
                r.enabled = false;
            InteractWithObject(other.gameObject);
            var len = _audio.clip.length;
            _audio.Play();
            // wait until the audio is done playing before destroying this object.
            Invoke("DisableAudio", len);
            Invoke("DestroySelf", len + .5f);
        }
    }

    /// <summary>
    /// Wrapper method so it can be called with a delay with Invoke().
    /// </summary>
    private void DisableAudio() {
        _audio.enabled = false;
    }

    /// <summary>
    /// Wrapper method so it can be called with a delay with Invoke().
    /// </summary>
    private void DestroySelf() {
        Destroy(gameObject);
    }
}
