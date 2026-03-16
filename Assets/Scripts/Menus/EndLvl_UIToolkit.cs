using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UIElements;

public class EndLvl_UIToolkit : MonoBehaviour
{
    UIDocument EndLvlMenu;
    Button UIButton;
    public EventSystem eventSystem;
    public bool DELETEME;
    private void OnEnable() {
        if (!TryGetComponent<UIDocument>(out EndLvlMenu))
            Debug.LogError($"{gameObject.name}: I need a UIDocument component!");
        UIButton = EndLvlMenu.rootVisualElement.Q(gameObject.name) as Button;
        if (UIButton == null)
            Debug.LogError($"{gameObject.name}: could not cast the root visual element as a button!");
        UIButton.RegisterCallback<ClickEvent>(OnButtonClick);
        if (DELETEME) {
            UIButton.Focus();
        }
    }
    private void OnButtonClick(ClickEvent evt) {
        Debug.Log($"{gameObject.name}'s button click detected.");
    }
}
