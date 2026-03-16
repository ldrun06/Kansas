using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DisplayTextWhenInArea : MonoBehaviour
{
    [SerializeField] private string messageToDisplay;
    public GameObject DialogueCanvas;
    public Image DialogueBackground;
    public TextMeshProUGUI DialogueText;

    private void OnTriggerEnter(Collider other) {
        if (string.Compare(other.gameObject.name, "Sarge", System.StringComparison.OrdinalIgnoreCase) == 0) {
            SetActive_MsgText(true);
        }
    }

    private void OnTriggerExit(Collider other) {
        if (string.Compare(other.gameObject.name, "Sarge", System.StringComparison.OrdinalIgnoreCase) == 0) {
            SetActive_MsgText(false);
        }
    }

    private void SetActive_MsgText(bool isSettingActive) {
        DialogueCanvas.SetActive(isSettingActive);
        DialogueBackground.enabled = !isSettingActive;
        DialogueText.text = isSettingActive ? messageToDisplay : "";
    }
}
