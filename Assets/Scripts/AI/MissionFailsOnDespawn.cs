using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class MissionFailsOnDespawn : MonoBehaviour {
    [Tooltip("Show this text when whoever that Sarge is escorting, dies.")]
    public TextMeshProUGUI deadText;
    public GlobalControl globalControl;
    private Health health;

    private Action IfDestroyedInGame, IfDestroyedByScript, ActionWhenDestroyed;

    private void Start() {
        gameObject.TryGetComponent_LogErrorOtherwise<Health>(out health, $"MFOD Diags: {gameObject.name}: I need a health component if I'm to use the MissionFailsOnDespawn script!");
        IfDestroyedInGame = () => {
            Debug.Log($"MFOD Diags: The script thinks that {gameObject.name} was destroyed in-game.");
            if (deadText != null)
                deadText.gameObject.SetActive(true);
            if (health != null && health.CurrHealth <= 0)// encountered strange behaviour where Unity will call OnDestroy() on this object while its scene is being loaded.
                                       // Makes no sense.
                globalControl.EndMission(didSargeSucceed: false);
        };
        ActionWhenDestroyed = IfDestroyedInGame;
        IfDestroyedByScript = () => {
            Debug.Log($"MFOD Diags: {gameObject.name}: I have been safely disposed by a script.");
        };
    }

    /// <summary>
    /// So we don't erroneously see the "this character died!" message when the character did not die during gameplay. Can't simply remove the script.
    /// For an unknown reason, the ActionWhenDestroyed is still carried out after script removal.
    /// </summary>
    public void Set_DestroyedByScript() {
        Debug.Log($"MFOD Diags: Theoretically, '{gameObject.name}' should not be activating the 'this character died' message on OnDestroy().");
        ActionWhenDestroyed = IfDestroyedByScript;
    }

    private void OnDestroy() {
        ActionWhenDestroyed();
    }
}
