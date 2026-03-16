using System.Collections;
using UnityEngine;
using UnityEngine.VFX;

/// <summary>
/// Original unmodified class was written by Matthew J. Spencer.
/// </summary>
public class Grenade : Explosive  {
    [SerializeField] private Rigidbody _rb;
    [SerializeField] private bool _isGhost;

    public override void Launch(Vector3 velocity, bool isGhost) {
        _isGhost = isGhost;
        _rb.AddForce(velocity, ForceMode.Impulse);
    }

    protected override void Aftermath_OfExplosion() {
        // not needed
    }
}