using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.VFX;

public class TankHealth : Health
{
    [SerializeField] private Explosive tankExpl;
    [SerializeField] private Transform deathClone;
    [SerializeField] private Renderer dc_treads;
    [SerializeField] private Renderer dc_treadCovers;
    [SerializeField] private Renderer dc_barrel;
    [SerializeField] private Renderer dc_turretBase;
    [SerializeField] private Renderer dc_underCarriage;
    private float alpha;
    private Coroutine deathFade;
    // Start is called before the first frame update
    void Start()
    {
        alpha = 1f;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public override void Set_BeingDamagedByFire() {
        return;
    }

    public override void AdjustHealth(float diff) {
        CurrHealth += diff;
        if (CurrHealth <= 0)
            StartDeath(0);
    }

    public override void StartDeath(int animID) {//The tank can only have one death anim.
        if (StartedDeathYet)
            return;
        StartedDeathYet = true;
        tankExpl.Explode();
        foreach (Transform t in transform)// death clone should start as inactive, so this should render visible the death clone.
            t.gameObject.SetActive(!t.gameObject.activeSelf);
        gameObject.TryGetComponent_LogErrorOtherwise<TankEngageEnemy>(out TankEngageEnemy ee, $"{gameObject.name}: I need a TankEngageEnemy script!");
        ee.StopAllCoroutines();
        ee.enabled = false;
        if (TryGetComponent<FieldOfView>(out FieldOfView fov)) {
            fov.StopAllCoroutines();
            fov.enabled = false;
        }
        if (TryGetComponent<Patrol>(out Patrol p)) {
            p.HaltNavigation();
            p.enabled = false;// the EngageEnemy script is disabled at this point, but its Fight_UpdateFrame() method can still be called.
            // So we disable the Patrol script so it won't do that anymore.
        }
        if (TryGetComponent<NavMeshAgent>(out NavMeshAgent nma)) { // NavMeshAgent's 'isStopped' property can't actually stop the agent in place.
            nma.SetDestination(transform.position);
        }
        if (TryGetComponent<AudioSource>(out AudioSource a))
            a.Stop();
        if (TryGetComponent<MiniMapMember>(out MiniMapMember mmm)) {
            mmm.CanStillBeOnMap = false;
            mmm.IsOnMap = false;
        }
        StartDeathAnimation(0);
    }

    public override void StartDeathAnimation(int animID) {
        Invoke("Start_FadeSequence", 20f);
    }

    IEnumerator FadeRoutine() {
        for (; ; ) {
            FadeOut_DeathClone();
            yield return new WaitForSeconds(.1f);
        }
    }

    private void FadeOut_DeathClone() {
        Color setThisAsColour = dc_treadCovers.material.color;
        if (alpha > 0f) {
            alpha -= .01f;
            setThisAsColour.a = alpha;
            //Debug.Log($"{gameObject.name}: an incremental fade...");

            dc_treadCovers.material.color =
            dc_treads.material.color =
            dc_barrel.material.color =
            dc_underCarriage.material.color =
            dc_turretBase.material.color = setThisAsColour;
        }
        else {
            Invoke("DestroySelf", .1f);
            StopAllCoroutines();
        }
    }

    /// <summary>
    /// Wrapper method to enable starting the routine after a delay.
    /// </summary>
    private void Start_FadeSequence() {
        if (TryGetComponent<Faction>(out Faction f)) {
            dc_treadCovers.material =
                dc_treads.material =
                dc_barrel.material =
                dc_underCarriage.material =
                dc_turretBase.material = f.deathClone_mat;
            deathFade = StartCoroutine(FadeRoutine());
        }
        else
            Debug.LogError($"{gameObject.name}: needs a faction script.");
    }
}
