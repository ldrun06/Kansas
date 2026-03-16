using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InstaKillPlayer : MonoBehaviour, IInteractible, IAffectCharacterHealth
{
    public float AmountedHealthAffected { get => -100.0f; set => AmountedHealthAffected = value; }

    public void InteractWithObject(GameObject player) {
        player.GetComponent<PlayerHealth>().AdjustHealth(AmountedHealthAffected);
    }

    private void OnTriggerEnter(Collider other) {
        InteractWithObject(other.gameObject);
    }
}
