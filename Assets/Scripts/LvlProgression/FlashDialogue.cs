using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices.WindowsRuntime;
using UnityEngine;

public class FlashDialogue : MonoBehaviour, IStartDialogue
{
    public GlobalControl _globalControl;
    [SerializeField] private string richTextString;
    [SerializeField] private int displayTime;
    [SerializeField] private AudioSource playThisSound;
    [SerializeField] private bool disableOnEnter;

    GlobalControl IStartDialogue.globalControl { get => _globalControl; set => _globalControl = value;  }

    private void OnTriggerEnter(Collider other) {
        if (other.gameObject.CompareTag("Player")) {
            if (!_globalControl.DialogueCanvas.activeSelf) {
                Run_FlashDialogue_Sequence(Format_RichText(richTextString), displayTime, FactionHelper.Global_PlayerFactionSelection);
                if (playThisSound != null)
                    playThisSound.Play();
                if (disableOnEnter) GetComponent<Collider>().enabled = false;
            }
        }
    }

    /// <summary>
    /// I can't use string interpolation when I pass the string into Run_FlashDialogue_Sequence, so the rich text markup is formatted here.
    /// </summary>
    /// <param name="richText">The rich text to have some strings replaced.</param>
    /// <returns>The UI-ready formatted rich text.</returns>
    private string Format_RichText(string richText) {
        string[] codeWordsForFormatting = { "PlayerFactionName", "EnemyFactionName", "PlayerFactionColour", "EnemyFactionColour" };
        string formattedRichText = richText.Replace("PlayerFactionName", _globalControl.playerCol)
            .Replace("EnemyFactionName", _globalControl.enemyCol)
            .Replace("PlayerFactionColour", _globalControl.playerHtml)
            .Replace("EnemyFactionColour", _globalControl.enemyHtml);
        return formattedRichText;
    }

    public void Run_Dialogue(string[] cards, float[] times, int faction) {
        // no-op
    }

    public void Run_FlashDialogue_Sequence(string card, float time, int faction) {
        _globalControl.Run_FlashDialogue_Sequence(card, time, faction);
    }
}
