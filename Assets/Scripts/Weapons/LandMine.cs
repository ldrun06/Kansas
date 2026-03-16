using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Android;

public class LandMine : Explosive
{
    public Renderer Base;
    public Renderer Latches;
    public Renderer Center;
    public bool IsDetected;

    private Color currEmissionColour;
    private bool isRedIncreasing;

    private void Start() {
        Set_Renderers(false);
    }

    public void Set_Detected() {
        IsDetected = true;
        Set_Renderers(true);
        Base.material.EnableKeyword("_EMISSION");
        isRedIncreasing = true;
        StartCoroutine(ChangeColours());
    }

    private void CycleEmissionColour() {
        var increment = isRedIncreasing ? .05f : -.05f;
        var newVal = Mathf.Clamp(currEmissionColour.r + increment, 0f, 1f);
        if (newVal >= 1f || newVal <= 0f)
            isRedIncreasing = !isRedIncreasing;
        currEmissionColour.r = newVal;
    }

    private IEnumerator ChangeColours() {
        var w = new WaitForSeconds(0.1f);
        while (true) {
            yield return w;
            CycleEmissionColour();
            Base.material.SetColor("_EmissionColor", currEmissionColour);
        }
    }

    private void Set_Renderers(bool active) {
        Base.GetComponent<Renderer>().enabled = active;
        Latches.GetComponent<Renderer>().enabled = active;
        Center.GetComponent<Renderer>().enabled = active;
    }

    public override void Launch(Vector3 vel, bool isGhost) {
        // intentional no-op.
    }

    protected override void Aftermath_OfExplosion() {
        // not needed
    }
}
