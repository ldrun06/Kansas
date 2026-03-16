using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DummyWeapon : MonoBehaviour
{
    [SerializeField] private GlobalControl _globalControl;

    private void Start() {
        _globalControl.Set_ChildRenderers_AccordingToFaction(transform, _globalControl.FactionMaterials.PlayerFactionSelection);
    }

    private void OnCollisionEnter(Collision collision) {
        if (TryGetComponent<AudioSource>(out AudioSource a)) {
            a.Play();
        }
    }
}
