using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Meant to enable a FOV script. Robots do not change their materials according to faction.
/// </summary>
public class RobotFaction : Faction
{
    private void Start() {
        Set_Mat();
    }
}
