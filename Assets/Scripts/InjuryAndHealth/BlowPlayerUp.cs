using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BlowPlayerUp : MonoBehaviour, IInteractible, IAffectCharacterHealth {

    public float AmountedHealthAffected { get => -100.0f; set => AmountedHealthAffected = value; }

    public void InteractWithObject(GameObject character) {
        if (character.TryGetComponent<Health>(out Health health)){
            health.IsExploding = true;
            health.SourceOfExplosion = gameObject;
            health.AdjustHealth(AmountedHealthAffected);
        }
    }

    private void OnTriggerEnter(Collider other) {
        //Debug.Log($"{gameObject.name}: {other.gameObject.name} hit the trigger for my 'BlowPlayerUp' script.");
        if (other.gameObject.layer != LayerMask.NameToLayer("Default") && other.gameObject.layer != LayerMask.NameToLayer("Ground/Opaque")) {
            InteractWithObject(other.gameObject);
            if (TryGetComponent<Explosive>(out Explosive ep))
                ep.Explode();
        }
    }
}
