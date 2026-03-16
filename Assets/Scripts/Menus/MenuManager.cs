using UnityEngine.UI;
using UnityEngine;
using System;

public static class MenuManager
{
    public static GameObject MenuCanvas, PauseMenu, EndLvlMenu, OptionsMenu, ObjectiveUpdateMenu;

    private static bool isInitialized() { // I can't use a "isInitialized" flag because in between scenes, the flag retains its value but the properties go to null.
        if (MenuCanvas == null || PauseMenu == null || EndLvlMenu == null || OptionsMenu == null || ObjectiveUpdateMenu == null)
            return false;
        return true;
    }

    public static void Init() {
        MenuCanvas = GameObject.Find("InGameMenuCanvas");
        PauseMenu = MenuCanvas.transform.Find("PausedMenu").gameObject;
        OptionsMenu = MenuCanvas.transform.Find("OptionsMenu").gameObject;
        EndLvlMenu = MenuCanvas.transform.Find("EndLvlMenu").gameObject;
        ObjectiveUpdateMenu = MenuCanvas.transform.Find("ObjectiveUpdateMenu").gameObject;

        MenuCanvas.DoAction_Recursively_OnSelf_AndChildeObjects((obj) => {
            if (obj.TryGetComponent<Button>(out Button b)) {
                ColorBlock cb = new ColorBlock();
                Color factionColour = GlobalControl.MaterialList[FactionHelper.Global_PlayerFactionSelection].color;
                Color highlightedOrPressed = new Color();
                highlightedOrPressed.r = factionColour.r + .25f;
                highlightedOrPressed.g = factionColour.g + .25f;
                highlightedOrPressed.b = factionColour.b + .25f;
                highlightedOrPressed.a = 1f;
                cb.normalColor = factionColour;
                cb.highlightedColor = cb.selectedColor = highlightedOrPressed;
                //cb.pressedColor = GlobalControl.ButtonPressedColour;
                cb.colorMultiplier = 1f;
                b.colors = cb;
            }
        });
    }

    /// <summary>
    /// The assumption is, that only one menu will be open at a time.
    /// </summary>
    /// <param name="isOpenning"></param>
    /// <param name="toMenu"></param>
    /// <param name="fromMenu"></param>
    public static void Open_OrClose_Menu(bool isOpenning, Menu toMenu, GameObject fromMenu = null) {
        if (!isInitialized()) Init();
        switch (toMenu) {
            case Menu.PauseMenu:
                PauseMenu.SetActive(isOpenning);
                OptionsMenu.SetActive(false);
                EndLvlMenu.SetActive(false);
                ObjectiveUpdateMenu.SetActive(false);
                break;
            case Menu.OptionsMenu:
                OptionsMenu.SetActive(isOpenning);
                PauseMenu.SetActive(false);
                EndLvlMenu.SetActive(false);
                ObjectiveUpdateMenu.SetActive(false);
                break;
            case Menu.EndLvlMenu:
                EndLvlMenu.SetActive(isOpenning);
                OptionsMenu.SetActive(false);
                PauseMenu.SetActive(false);
                ObjectiveUpdateMenu.SetActive(false);
                break;
            case Menu.ObjectiveUpdateMenu:
                ObjectiveUpdateMenu.SetActive(isOpenning);
                OptionsMenu.SetActive(false);
                EndLvlMenu.SetActive(false);
                PauseMenu.SetActive(false);
                break;
        }

        if (fromMenu != null)
            fromMenu.SetActive(!isOpenning);// can't have two menus open at once
    }
}
