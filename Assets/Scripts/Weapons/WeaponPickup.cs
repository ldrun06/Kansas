using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// ASSUMES that the pickup object (the spinning one) has the same name as the item in the
/// player's inventory that we're updating.
/// </summary>
public class WeaponPickup : MonoBehaviour, IInteractible
{
    [SerializeField] private string weaponName;
    [SerializeField] private GlobalControl _globalControl;
    AudioSource _audio;
    private void Start() {
        _audio = GetComponent<AudioSource>();
        _globalControl.Set_ChildRenderers_AccordingToFaction(transform, _globalControl.FactionMaterials.PlayerFactionSelection);
    }

    public void InteractWithObject(GameObject other) {
        if (other.gameObject.TryGetComponent<Weapons>(out Weapons w)) {
            w.Pickup_Ammo(weaponName);
        }
    }

    private void OnTriggerEnter(Collider other) {
        if (other.gameObject.layer == LayerMask.NameToLayer("Player")) {
            GetComponent<Collider>().enabled = false;
            InteractWithObject(other.gameObject);
            if (TryGetComponent<Renderer>(out Renderer r)) // so it immediately disappears.
                r.enabled = false;
            var len = _audio.clip.length;
            _audio.Play();
            // de-render all the childe objects
            for (int i = 0; i < gameObject.transform.childCount; i++) {
                gameObject.transform.GetChild(i).gameObject.SetActive(false);
            }
            // wait until the audio is done playing before destroying this object.
            Invoke("DisableAudio", len);
            Invoke("DestroySelf", len + .5f);
        }
    }

    private void DisableAudio() {
        _audio.enabled = false;
    }

    // encapsulated here so I can call it with a delay with Invoke()
    private void DestroySelf() {
        Destroy(gameObject);
    }
}
