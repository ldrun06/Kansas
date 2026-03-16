using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DrownCharacter : MonoBehaviour, IInteractible, IAffectCharacterHealth {
    [Tooltip("Script has a GlobalControl so that the end menu is pulled up immediately.")]
    public GlobalControl GlobalControl;
    public float AmountedHealthAffected { get => -100.0f; set => AmountedHealthAffected = value; }

    public void InteractWithObject(GameObject victim) {
        if (victim.TryGetComponent<Health>(out Health h)) {
            h.AdjustHealth(AmountedHealthAffected);
            h.IsDrowning = true;
            GlobalControl.EndMission(didSargeSucceed: false);
        }
    }

    private void OnTriggerEnter(Collider other) {
        InteractWithObject(other.gameObject);
    }
}
