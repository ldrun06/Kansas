using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RobotHealth : Health {
    public bool LeftGunFunctional;
    public bool RightGunFunctional;

    [SerializeField] private float MinHealthForLeftGunToWork;
    [SerializeField] private float MinHealthForRightGunToWork;
    [SerializeField] private GameObject leftGun;
    [SerializeField] private GameObject rightGun;
    [SerializeField] private GameObject torso;
    [SerializeField] private Renderer robotBase;

    private RobotEngageEnemy robotEngageEnemy;
    // At the time of robot death, these two properties are being evaluated to true when they should be false. No clue why, but this makes them
    // useless. I'm still keeping them here in the hopes that I someday find why they're being evaluated to true.
    public bool leftGunAttached;
    public bool rightGunAttached;

    [Header("Death Clone Components. They have to be destroyed separately because they break off of the main body.")]
    [SerializeField] private Renderer leftGunDeathCloneRenderer;
    [SerializeField] private Collider leftGunDeathCloneCollider;
    [SerializeField] private Renderer leftGunDeathCloneMuzzleRenderer;
    [SerializeField] private Collider leftGunDeathCloneMuzzleCollider;
    [SerializeField] private Renderer rightGunDeathCloneRenderer;
    [SerializeField] private Collider rightGunDeathCloneCollider;
    [SerializeField] private Renderer rightGunDeathCloneMuzzleRenderer;
    [SerializeField] private Collider rightGunDeathCloneMuzzleCollider;
    [SerializeField] private Renderer torsoDeathCloneRenderer;
    [SerializeField] private Collider torsoDeathCloneCollider;

    public override void StartDeath(int animID) {
        //Debug.Log($"RobotHealth Diags: starting death.");
        robotEngageEnemy.DecommissionFlamethrower();
        robotEngageEnemy.enabled = false;
        robotEngageEnemy.isInFlameMode = false;
        DropTorso();
        torsoDeathCloneRenderer.transform.parent = null;
        StartCoroutine(FadeOut(torsoDeathCloneRenderer));
        StartCoroutine(FadeOut(robotBase));
        Invoke("DestroySelf", fadeTime);
    }

    public override void StartDeathAnimation(int animID) {
        //
    }

    // Start is called before the first frame update
    void Start()
    {
        gameObject.TryGetComponent_HardCodedErrorMsg<RobotEngageEnemy>(out robotEngageEnemy);
        LeftGunFunctional = true;
        RightGunFunctional = true;
        leftGunAttached = true;
        rightGunAttached = true;
    }

    public override void AdjustHealth(float diff) {
        //Debug.Log($"RobotHealth Diags: {gameObject.name}: My health has been affected by {diff}");
        base.AdjustHealth(diff);
        // encountered strange behaviour where leftGunAttached is evaluating as true, even though it was showing as false
        // in the inspector. This only happened when the Object was fatally hit. Hence the below check.
        
    }

    // Update is called once per frame
    void Update()
    {
        if (!StartedDeathYet && CheckAmIDying()) {
            StartedDeathYet = true;
            StartDeath(animID: 0);
        }
        else {
            LeftGunFunctional = CurrHealth >= MinHealthForLeftGunToWork;
            if (!LeftGunFunctional && leftGunAttached) {
                //Debug.Log($"RobotHealth Diags: !LeftGunFunctional and leftGunAttached");
                leftGunAttached = false;
                DropLeftGun();
                if (leftGunDeathCloneRenderer != null) {
                    leftGunDeathCloneRenderer.transform.parent = null;
                    StartCoroutine(FadeOut(leftGunDeathCloneRenderer));
                }
                if (leftGunDeathCloneMuzzleRenderer != null)
                    StartCoroutine(FadeOut(leftGunDeathCloneMuzzleRenderer));
            }
            RightGunFunctional = CurrHealth >= MinHealthForRightGunToWork;
            if (!RightGunFunctional && rightGunAttached) {
                rightGunAttached = false;
                DropRightGun();
                if (rightGunDeathCloneRenderer != null) {
                    rightGunDeathCloneRenderer.transform.parent = null;
                    StartCoroutine(FadeOut(rightGunDeathCloneRenderer));
                }
                if (rightGunDeathCloneMuzzleRenderer != null)
                    StartCoroutine(FadeOut(rightGunDeathCloneMuzzleRenderer));
            }
        }
    }

    // Encountered weird behaviours where the gunAttached flags would be returning true when nothing in my code could have set them
    // back to true. Causing null ref errors. Hence all the null ref checks.
    // So these methods were being called multiple times when they're designed to be called once. Odd behaviour.
    private void DropLeftGun() {
        if (leftGun != null) leftGun.SetActive(false);

        if (leftGunDeathCloneCollider != null) leftGunDeathCloneCollider.enabled = true;
        if (leftGunDeathCloneMuzzleRenderer != null) leftGunDeathCloneMuzzleRenderer.enabled = true;
        if (leftGunDeathCloneMuzzleCollider != null) leftGunDeathCloneMuzzleCollider.enabled = true;
        if (leftGunDeathCloneRenderer != null) {
            leftGunDeathCloneRenderer.enabled = true;
            var rb = leftGunDeathCloneRenderer.gameObject.AddComponent<Rigidbody>();
            if (rb != null) rb.AddTorque(10f, 0f, 0f, ForceMode.Impulse);
        }
    }

    // Due to the aforementioned strange behaviours, a bunch of null checks are needed here.
    private void DropRightGun() {
        if (rightGun != null) rightGun.SetActive(false);

        if (rightGunDeathCloneCollider != null) rightGunDeathCloneCollider.enabled = true;
        if (rightGunDeathCloneMuzzleRenderer != null) rightGunDeathCloneMuzzleRenderer.enabled = true;
        if (rightGunDeathCloneMuzzleCollider != null) rightGunDeathCloneMuzzleCollider.enabled = true;
        if (rightGunDeathCloneRenderer != null){ 
            rightGunDeathCloneRenderer.enabled = true;
            var rb = rightGunDeathCloneRenderer.gameObject.AddComponent<Rigidbody>();
            if (rb != null) rb.AddTorque(10f, 0f, 0f, ForceMode.Impulse);
        }
    }

    private void DropTorso() {
        torso.SetActive(false);
        torsoDeathCloneRenderer.enabled = true;
        torsoDeathCloneCollider.enabled = true;
        Rigidbody rb = null;
        if (!torsoDeathCloneRenderer.TryGetComponent<Rigidbody>(out rb)) {
            rb = torsoDeathCloneRenderer.gameObject.AddComponent<Rigidbody>();
            if (rb != null) rb.AddTorque(10f, 0f, 20f, ForceMode.Impulse);
            if (rb != null) rb.AddForce(torsoDeathCloneRenderer.transform.forward + 3f*Vector3.up, ForceMode.Impulse);
        }
    }
}
