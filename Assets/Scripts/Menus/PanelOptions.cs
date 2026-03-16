using Newtonsoft.Json.Bson;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using UnityEngine.UIElements;

public class PanelOptions : MonoBehaviour {
    public Selectable DefaultButton;
    public EventSystem eventSystem;

    private ButtonOptions buttonOptions;
    private void OnEnable() {
        if (DefaultButton == null)
            Debug.LogError($"{gameObject.name} needs a default Selectable!");
        if (DefaultButton is UnityEngine.UI.Button && DefaultButton.TryGetComponent<ButtonOptions>(out buttonOptions))
            buttonOptions.OnInit();// strange that when Select() and SetSelectedGameObject are both called, I still need to call this method.
        if (DefaultButton.interactable) {
            GetButtonReady(DefaultButton);
        }
        else {
            var Button = DefaultButton.FindSelectableOnDown() ??
                DefaultButton.FindSelectableOnUp() ??
                DefaultButton.FindSelectableOnLeft() ??
                DefaultButton.FindSelectableOnRight();
            GetButtonReady(Button);
        }
    }
    private void GetButtonReady(UnityEngine.UI.Selectable b) {
        b.Select();
        eventSystem.SetSelectedGameObject(b.gameObject);
    }
}
