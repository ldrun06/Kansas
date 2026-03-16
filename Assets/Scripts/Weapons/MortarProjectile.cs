using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MortarProjectile : Explosive
{
    public override void Launch(Vector3 vel, bool isGhost) {
        //Do Nothing
    }

    private void OnCollisionEnter(Collision collision) {
        Explode();
    }

    protected override void Aftermath_OfExplosion() {
        // not needed
    }
}
