using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class MissionFailsOnDespawnCoroutineVersion : MonoBehaviour {
    [Tooltip("Show this text when whoever that Sarge is escorting, dies.")]
    public TextMeshProUGUI deadText;
    public GlobalControl globalControl;
    private Health health;

    [SerializeField] private float timeBetweenDeadChecks;

    private void Start() {
        gameObject.TryGetComponent_HardCodedErrorMsg<Health>(out health);
        StartCoroutine(CheckIfImDead());
    }

    private IEnumerator CheckIfImDead() {
        while (enabled) {
            if (health != null && health.CurrHealth <= 0) { // encountered strange behaviour where Unity will call OnDestroy() on this object while its scene is being loaded.
                deadText.gameObject.SetActive(true);
                globalControl.EndMission(didSargeSucceed: false);
            }
            yield return new WaitForSeconds(timeBetweenDeadChecks);
        }
    }
}
