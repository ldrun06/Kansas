using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AimForwardWhileRunning : MonoBehaviour
{
    private float coolDown;

    [SerializeField] private AudioSource audioSrc;
    [SerializeField] private float numFramesToWaitBeforeFiringAgain;
    [SerializeField] private float distanceThatCanBeShot;
    [Tooltip("Where the NPC's 'eyes' are. An amount elevated above the Transform.")]
    [SerializeField] private float verticalAimOffset;
    [SerializeField] private float projectileLifetime;
    [SerializeField] private float dmgAmt;
    [SerializeField] private GameObject projectile;
    [Tooltip("If this is non-zero, the projectiles will travel at this speed instead of that dictated by the projectile's template's BulletScript.")]
    [SerializeField] private float customizedProjectileTravelSpeed;
    [SerializeField] private Transform projectileSpawnSpot;

    void Update()
    {
        coolDown = (coolDown > 0) ? (coolDown - 1) : 0f;
        if (coolDown == 0 &&
            !audioSrc.isPlaying &&
            Physics.Raycast(transform.position + Vector3.up * verticalAimOffset, transform.forward, out RaycastHit hit, distanceThatCanBeShot, (1 << 3)) //'3' is the player layer
            ) {
            //Debug.Log("Player layer obj was detected by raycast.");
            coolDown = numFramesToWaitBeforeFiringAgain;
            audioSrc.Play();

            var thisShot = Instantiate(projectile, projectileSpawnSpot.position, projectileSpawnSpot.rotation);
            thisShot.TryGetComponent_LogErrorOtherwise<Lifetime>(out Lifetime ttl, $"{thisShot.name}: I need a Lifetime component!");
            ttl.doIDespawn = true;
            ttl.timeToLive = projectileLifetime;
            thisShot.TryGetComponent_LogErrorOtherwise<Rigidbody>(out Rigidbody physics, $"{thisShot.name}: I need a RigidBody component!");
            thisShot.TryGetComponent_LogErrorOtherwise<BulletScript>(out BulletScript bulletScript, $"{thisShot.name}: I need a BulletScript component!");
            bulletScript.AmountDamage = dmgAmt;
            if (customizedProjectileTravelSpeed != 0)
                bulletScript.TravelSpeed = customizedProjectileTravelSpeed;
            Vector3 dir = (hit.point - projectileSpawnSpot.position).normalized;
            physics.velocity = dir * bulletScript.TravelSpeed;
        }
        else {
            //Debug.Log("The raycast hit nothing in layer 3");
        }
    }
}
