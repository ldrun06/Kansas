using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.VFX;

public class Combustible : Explosive
{
    public GameObject RemainingObjAfterExplosion;
    public GameObject AfterExplFlame;
    [Tooltip("How high above the exploded object's transform.position to place the flame that burns after the explosion.")]
    public float AfterFlameVerticalOffset;
    public override void Launch(Vector3 vel, bool isGhost) {
        // do nothing
    }

    /// <summary>
    /// ASSUMES that a childe object has a Light component.
    /// </summary>
    protected override void Aftermath_OfExplosion() {
        if (gameObject != null) {
            Instantiate(RemainingObjAfterExplosion, transform.position, transform.rotation); // the destroyed remains of the barrel.
            var flame = Instantiate(AfterExplFlame, transform.position + Vector3.up * AfterFlameVerticalOffset, AfterExplFlame.transform.rotation);// the fire, which is set to despawn after a few seconds.
            flame.TryGetComponent_LogErrorOtherwise<Lifetime>(out Lifetime lifetime, $"{gameObject.name}: I need a Lifetime component for the afterburning fire!");
            flame.TryGetComponent_LogErrorOtherwise<VisualEffect>(out VisualEffect ve, $"{gameObject.name}: I need to spawn a VisualEffect for the afterburning fire!");

            var lightObj = flame.transform.GetChild(0).gameObject;
            var light = lightObj.GetComponent<Light>();//a component check is already done in the light object.
            lightObj.TryGetComponent_LogErrorOtherwise<LightFlicker>(out LightFlicker flckr, $"{gameObject.name}: my childe object needs a LightFlicker component!");

            lifetime.enabled = ve.enabled = light.enabled = flckr.enabled = true;
            InflictDamage();
            ShakeCamera();
        }
    }
}
