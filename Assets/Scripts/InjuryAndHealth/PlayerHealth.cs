using StarterAssets;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices.WindowsRuntime;
using UnityEngine;
using System.Linq;
using UnityEngine.Animations.Rigging;
using UnityEngine.InputSystem;

public class PlayerHealth : Health
{
    public GlobalControl _globalControl;
    [SerializeField] private GameObject electrocutedDeathClone;
    [SerializeField] private GameObject electrocutionVFXandSFX;
    /// <summary>
    /// Debugging purposes.
    /// </summary>
    public float HealthDisplay;
    private ThirdPersonController _controller;
    private Animator _anim;
    private float _deathAnimTime;

    // Start is called before the first frame update
    void Start()
    {
        if (!TryGetComponent<Animator>(out _anim))
            Debug.LogError($"{gameObject.name} needs an Animator component!");
        SetAnimIDs();
        Initialize_Fields();
        if (!TryGetComponent<ThirdPersonController>(out _controller))
            Debug.LogError($"{gameObject.name} needs a ThirdPersonController component!");
    }

    // Update is called once per frame
    void Update()
    {
        if (!CheckAmIDying())
            HealthDisplay = _currHealth;
    }

    public override void AdjustHealth(float diff) {
        CurrHealth = Mathf.Clamp(CurrHealth + diff, 0f, 100f);
        //Debug.Log("AdjustHealth method: \n" + gameObject.name + "'s Health is now: " + _currHealth);
        _globalControl.AdjustGlobalHealthBar(_currHealth / MaxHealth);
    }

    public override void StartDeath(int animID) {
        if (StartedDeathYet)
            return;
        if (IsDrowning)
            _globalControl.Set_DrowningText();
        StartedDeathYet = true;
        StartDeathAnimation(animID);
        GetComponent<PlayerInput>().DeactivateInput();
        
        AnimationClip[] infos = _anim.runtimeAnimatorController.animationClips;

        AnimationClip info = infos.FirstOrDefault(
                (clip) => {
                string nextAnimName = "death-standing";
                if (_controller.isCrouched)
                    nextAnimName = "death-crouch";
                else if (_controller.isProne)
                    nextAnimName = "death-prone";
                // exploding and fiery deaths take precedence
                if (IsExploding)
                    nextAnimName = "exploding-death";
                else if (IsDyingFromFire)
                    nextAnimName = "death-fiery-panic";
                return (string.Compare(clip.name, nextAnimName, StringComparison.OrdinalIgnoreCase) == 0);
            }
        );
        if (info == default(AnimationClip))
            Debug.LogError($"{gameObject.name}: could not find the relevant death animation clip.");
        float len = info.length;
        StartCoroutine(EndMission_WithDelay_AndArgs(didSargeSucceed: false, len));
    }

    private IEnumerator EndMission_WithDelay_AndArgs(bool didSargeSucceed, float time) {
        yield return new WaitForSeconds(time);
        _globalControl.EndMission(didSargeSucceed);
    }

    public override void StartDeathAnimation(int animID) {
        if (animID == _animIDIsOnFire) {
            StopCoroutine(fireDamageCoroutine);
            if (TryGetComponent<RigBuilder>(out RigBuilder r)) {
                r.enabled = false;
            }
            _controller.IsDyingByFire = true;
            _setHumanoidOnFire.SetBody_OnFire();
            _animator.SetBool(animID, true);
        }
        else if (animID == _animIDBeingElectrocuted) {
            gameObject.DoAction_Recursively_OnSelf_AndChildeObjects((obj) => {
                if (obj.TryGetComponent<Renderer>(out Renderer r))
                    r.enabled = false;
            });
            var deathClone = Instantiate(electrocutedDeathClone, transform.position, transform.rotation);
            deathClone.TryGetComponent_LogErrorOtherwise<Animator>(out Animator anim, $"{deathClone.name}: I need an animator component!");
            anim.SetTrigger(animID);

            deathClone.TryGetComponent_LogErrorOtherwise<ElectrifiedDeathClone>(out ElectrifiedDeathClone edc, $"{deathClone.name}: " +
                $" I need an ElectrifiedDeathClone component!");
            gameObject.TryGetComponent_LogErrorOtherwise<Weapons>(out Weapons weapons, $"{gameObject.name}: I need a Weapons component!");
            edc.Drop_DummyWeapon(weapons.CurrWeapon.name);

            var vfxSFX = Instantiate(electrocutionVFXandSFX, transform.position + Vector3.up, transform.rotation);
            vfxSFX.name = "Electroction VFX";
            vfxSFX.layer = 3;
            vfxSFX.transform.Rotate(Vector3.up * 180);
            vfxSFX.TryGetComponent_LogErrorOtherwise<ParticleSystem>(out ParticleSystem ps, $"{vfxSFX.name}: I need a ParticleSystem component!");
            vfxSFX.TryGetComponent_LogErrorOtherwise<AudioSource>(out AudioSource a, $"{vfxSFX.name}: I need an AudioSource component!");
            ps.Play();
            a.Play();

            deathClone.name = "Sarge's Electrocuted Death Clone";
        }
        else { 
            _animator.SetTrigger(animID);
        }
    }
}
