using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class IncineratePlayer : MonoBehaviour, IInteractible, IAffectCharacterHealth {

    public float AmountedHealthAffected { get => -100.0f; set => AmountedHealthAffected = value; }

    public void InteractWithObject(GameObject character) {
        Health h;
        if (character.TryGetComponent<Health>(out h)) {
            h.IsDyingFromFire = true;
            h.AdjustHealth(AmountedHealthAffected);
        }
    }

    private void OnTriggerEnter(Collider other) {
        InteractWithObject(other.gameObject);
    }
}
