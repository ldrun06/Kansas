using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class VehicleExpl : Explosive
{
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public override void Launch (Vector3 v, bool b) {
        // do nuffin'
    }

    protected override void Aftermath_OfExplosion() {
        // not needed
    }
}
