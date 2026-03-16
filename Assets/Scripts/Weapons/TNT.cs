using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TNT : Explosive
{
    public override void Launch(Vector3 vel, bool isGhost) {
        // do nothing
    }

    protected override void Aftermath_OfExplosion() {
        // not needed
    }
}
