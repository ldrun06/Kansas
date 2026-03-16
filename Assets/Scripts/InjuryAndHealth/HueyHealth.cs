using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HueyHealth : Health {
    [SerializeField] private float deathSpinningSpeedInSeconds;
    [SerializeField] private float deathFallingSpeed;
    [SerializeField] private float maxFallingDistanceDuringDeath;
    [Tooltip("A '1' means a 45 degree angle. Above that means a steeper angle. A negative value means the huey is 'falling upward'.")]
    [SerializeField] private float deathFallingSteepness;
    [SerializeField] private float deathTurningSharpness;
    [SerializeField] private VehicleExpl hueyExpl;

    private HueyPatrol patrol;
    private HueyEngageEnemy engageEnemy;
    private AudioSource helicopterSFX;
    private Coroutine spinningCoroutine;
    public override void StartDeath(int animID) {
        engageEnemy.Engaged = false;
        engageEnemy.ShutOffMachineGun();
        patrol.StopAllCoroutines();
        StartDeathAnimation(animID);
    }

    public override void StartDeathAnimation(int animID) {
        StartCoroutine(DeathMovement());
    }

    // Start is called before the first frame update
    void Start()
    {
        gameObject.TryGetComponent_LogErrorOtherwise<HueyPatrol>(out patrol, $"{gameObject.name}: I need an NPC_HueyPatrol component!");
        gameObject.TryGetComponent_LogErrorOtherwise<HueyEngageEnemy>(out engageEnemy, $"{gameObject.name}: I need a HueyEngageEnemy component!");
        gameObject.TryGetComponent_LogErrorOtherwise<AudioSource>(out helicopterSFX, $"{gameObject.name}: I need an AudioSource component!");
        spinningCoroutine = null;
    }

    // Update is called once per frame
    void Update() {
        if (!StartedDeathYet && CurrHealth <= 0) {
            StartDeath(0);
            StartedDeathYet = true;
        }
    }

    private IEnumerator DeathMovement() {
        Vector3 startPos = transform.position;

        UnityEngine.Random.InitState(this.GetUnixEpoch());
        var xDir = Mathf.Round(UnityEngine.Random.Range(1f, 10f));
        if ((int)xDir % 2 == 0)
            xDir = -1f;
        Vector3 deathSpinDir = Vector3.forward + Vector3.down*deathFallingSteepness + Vector3.right * xDir * deathTurningSharpness;

        if (Physics.Raycast(startPos, deathSpinDir, out RaycastHit hit, maxFallingDistanceDuringDeath, (1 << 6))) {
            spinningCoroutine = StartCoroutine(Spinning());

            var endPos = hit.point;
            var lerpDist = Vector3.Distance(startPos, endPos);
            var timeForWholeMovement = lerpDist / deathFallingSpeed;
            yield return transform.Lerp_Transform_ToAnotherSpot(endPos, timeForWholeMovement);
        }
        IBlowUp();
    }

    private IEnumerator Spinning() {
        //Debug.Log($"{gameObject.name}: starting my Spinning Coroutine.");
        while (true) {
            Quaternion rotate90Degrees = Quaternion.LookRotation(transform.right, Vector3.up);
            yield return transform.Slerp_Transform(rotate90Degrees, deathSpinningSpeedInSeconds);
        }
    }

    /// <summary>
    /// Makes an assumption about how long the hueyExplosion will take.
    /// </summary>
    private void IBlowUp() {
        StopAllCoroutines();//to stop spinning.
        helicopterSFX.Stop();
        hueyExpl.Explode();
        List<Collider> cArr = new ();
        gameObject.DoAction_Recursively_OnSelf_AndChildeObjects((obj) => {
            if (obj.TryGetComponent<Renderer>(out Renderer r))
                r.enabled = false;
            obj.GetComponents<Collider>(cArr);
            if (cArr.Count > 0)
            {
                foreach (Collider c in cArr)
                    c.enabled = false;
            }
        });
        Invoke("DestroySelf", 10f);
    }
}