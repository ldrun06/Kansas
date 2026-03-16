using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HueyFaction : Faction
{
    public Renderer cabin;
    public Renderer motor;
    public Renderer tail;
    public Renderer tailProp;
    public Renderer topSpinner;
    public Material InteriorWallMat;
    void Start() {
        Set_Mat();
        cabin.material = motor.material = tail.material = tailProp.material = topSpinner.material = mat;
        if (deathCloneParentTrnsfm != null)
            _globalControl.Set_ChildRenderers_AccordingToFaction(deathCloneParentTrnsfm, FactionAssignment);
        if (InteriorWallMat != null) {// ASSUMES that the interior is using the URP Lit shader.
            int colourID = Shader.PropertyToID("_BaseColor");
            Color c = Color.yellow;
            switch (FactionHelper.Global_PlayerFactionSelection) {
                case 0: // tan
                    break;
                case 1://green
                    c = Color.green;
                    break;
                case 2: // red
                    c = Color.red;
                    break;
                case 3: // blue
                    c = Color.blue;
                    break;
                case 4: // grey
                    c = Color.grey;
                    break;
                default:
                    Debug.LogError($"FactionHelper.Global_PlayerFactionSelection has a weird value assigned to it. It is: {FactionHelper.Global_PlayerFactionSelection}, when it should be between 0 and 4 inclusive.");
                    break;
            }
            InteriorWallMat.SetColor(colourID, c);
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
