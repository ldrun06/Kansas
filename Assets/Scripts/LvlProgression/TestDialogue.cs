using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices.WindowsRuntime;
using UnityEngine;

public class TestDialogue : MonoBehaviour, IStartDialogue
{
    public GlobalControl _globalControl;

    GlobalControl IStartDialogue.globalControl { get => _globalControl; set => _globalControl = value;  }

    private void OnTriggerEnter(Collider other) {
        // get the dot p[roduct between the Player's forward dir and the trigger's forward dir. 
        if (other.gameObject.CompareTag("Player")) {
            Vector3 myDir = transform.forward;
            Vector3 colliderDir = other.transform.forward;
            float dirCompare = Vector3.Dot(myDir, colliderDir);
            if (dirCompare > 0f) {
                Run_FlashDialogue_Sequence($"<color={_globalControl.playerHtml}>Sergeant Hawk</color> and <color={_globalControl.playerHtml}>Colonel Grimm</color> escape moments before the <color={_globalControl.playerHtml}>{_globalControl.playerCol} Base</color> is overrun by the <color={_globalControl.enemyHtml}>{_globalControl.enemyCol} Army</color>...", 10f, FactionHelper.Global_PlayerFactionSelection);
            }
        }
    }

    public void Run_Dialogue(string[] cards, float[] times, int faction) {
        // no-op
    }

    public void Run_FlashDialogue_Sequence(string card, float time, int faction) {
        _globalControl.Run_FlashDialogue_Sequence(card, time, faction);
    }
}
