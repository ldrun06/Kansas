using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TankFaction : Faction
{
    public Renderer armour;
    public Renderer treadCovers;
    public Renderer treads;
    public Renderer barrel;
    public Renderer turretBase;
    public Renderer undercarriage;
    void Start() {
        Set_Mat();
        armour.material = treadCovers.material = treads.material = barrel.material = turretBase.material = undercarriage.material = mat;
        _globalControl.Set_ChildRenderers_AccordingToFaction(deathCloneParentTrnsfm, FactionAssignment);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
