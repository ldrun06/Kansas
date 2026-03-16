using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface IStartCutscene
{
    public CameraSequence CamSeq { get; set; }
    public GlobalControl globalControl { get; set; }

    /// <summary>
    /// Resets Sarge's position on the minimap to correspond to where he starts at the end of the cutscene.
    /// </summary>
    public void Reset_Sarge_OnMiniMap();

    /// <summary>
    /// Wrapper function that simply returns void. Allows the implementor of IStartCutscene to start a cutscene anyway they choose.
    /// </summary>
    public void Start_Cutscene(int sceneID);

    /// <summary>
    /// Stops the cutscene. Included so players can interrupt it when they want to.
    /// </summary>
    public void End_Cutscene(int sceneID);
}
