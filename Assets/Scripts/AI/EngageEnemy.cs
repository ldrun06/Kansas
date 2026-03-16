using System.Collections;
using System.Collections.Generic;
using System.IO.Pipes;
using System.Runtime.CompilerServices;
using UnityEngine;


[System.Serializable]
public class FlameSettings {
    public ParticleSystem Emission;
    public FlamethrowerTrigger Trigger;
    public bool IsFlaming;
}

public abstract class EngageEnemy : MonoBehaviour
{
    protected FieldOfView fov;
    [Tooltip("Allows an NPC to have a simplified set-up in case it doesn't need any enemy detection script such as Patrol or FieldOfView.")]
    public bool IsCinematic;

    [Tooltip("Set by the FOV script.")]
    public Health targetHealth;
    public GlobalControl globalControl;
    public bool Engaged;
    public GameObject _aimAtObj;
    public GameObject bullet;
    public float dmgAmt;
    public float projectileLifetime;
    [SerializeField] private bool isGrenadeLauncher;
    [SerializeField] private float grenLauncherAmmoSpeed;
    public bool IsFlmThwr;
    public FlameSettings flameSettings;
    public int FiringInterval;
    public bool isMchnGn;
    public Transform projectilePos;
    public Vector3 _aimDir;
    public AudioSource gunShot;
    [Tooltip("The person, or part of the person, that was sighted.")]
    public GameObject _targetRef;
    public GameObject shellCasing;
    /// <summary>
    /// Counting how many frames this AI has been firing.
    /// </summary>
    protected int frameCount;
    protected bool isMchnGn_Firing;
    protected ParticleSystem _currentFire;
    /// <summary>
    /// So that the enemy shoots less accurately on lower difficulty settings.
    /// </summary>
    public Vector3 _aimOffset;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {

    }

    /// <summary>
    /// Called repeatedly from Patrol's Update() method, when EngageEnemy.Engaged is true.
    /// </summary>
    /// <param name="enemyRef"></param>
    public abstract void Fight_UpdateFrame(GameObject enemyRef);

    public void Initialize_Fields() {
        _aimOffset = Vector3.zero;
        frameCount = -1;
        if (!IsCinematic)
            gameObject.TryGetComponent_LogErrorOtherwise<FieldOfView>(out fov, $"{gameObject.name}: I need a FieldOfView component!");
    }

    public void Init_AimAtObj() {
        _aimAtObj = new GameObject("aimAtMe");
        _aimAtObj.transform.SetParent(_targetRef.transform);
        float amtToAimHigher = 0f;
        if (_targetRef.layer != LayerMask.NameToLayer("Player"))
            amtToAimHigher = 1f;

        _aimAtObj.transform.localPosition = new Vector3(0f, amtToAimHigher, 0f);
    }

    public void OffsetAim() {
        float variance;
        if (_targetRef.layer != LayerMask.NameToLayer("Player")) { // NPCs are more accurate against each other.
            variance = globalControl.HardVariance / 2f;
            _aimOffset = new Vector3(Random.Range(-variance, variance),
                Random.Range(-variance, variance),
                Random.Range(-variance, variance)
                );
        }
        else { 
            switch (GlobalControl.AIAccuracy) {
                case (GlobalControl.AIAccuracySetting.Deadly):
                    //Debug.Log($"EngageEnemy Diags: {gameObject.name}: I'm firing with AIAccuracySetting.Deadly.");
                    variance = globalControl.HardVariance;
                    break;
                case (GlobalControl.AIAccuracySetting.ModerateAccuracy):
                    //Debug.Log($"EngageEnemy Diags: {gameObject.name}: I'm firing with AIAccuracySetting.ModerateAccuracy.");
                    variance = globalControl.MediumVariance;
                    break;
                default:
                    //Debug.Log($"EngageEnemy Diags: {gameObject.name}: I'm firing with AIAccuracySetting.Poor.");
                    variance = globalControl.EasyVariance;
                    break;
            }
            float x = Random.Range(-variance, variance);
            float y = Random.Range(-variance, variance);
            float z = Random.Range(-variance, variance);
            _aimOffset = new Vector3(x, y, z);
        }
    }

    public virtual void FireAShot() {
        if (!GlobalControl.IsPaused) {
            if (!isMchnGn) { // the SFX is activated/deactivated appropriately in a childe class.
                gunShot.Play();
                globalControl.Remember_AudioClip(gunShot);
            }
            InstantiateProjectile();
        }
    }

    protected void InstantiateProjectile(Transform startTrnsfrm = null) {
        Vector3 pos = startTrnsfrm == null ? projectilePos.position : startTrnsfrm.position;
        Quaternion rot = startTrnsfrm == null ? projectilePos.rotation : startTrnsfrm.rotation;
        var thisShot = Instantiate(bullet, pos, rot);
        //Debug.Log($"EngageEnemy Diags: {gameObject.name}: instantiated a projectile.");
        thisShot.transform.forward = _aimDir;
        var ttl = thisShot.GetComponent<Lifetime>();
        ttl.doIDespawn = true;
        ttl.timeToLive = projectileLifetime;
        var physics = thisShot.GetComponent<Rigidbody>();
        var bulletScript = thisShot.GetComponent<BulletScript>();

        if (isGrenadeLauncher) {
            physics.useGravity = true;//the gren laucher's ammo moves in an arc, instead of straight across.
            physics.velocity = _aimDir * grenLauncherAmmoSpeed;
        }
        else
            physics.velocity = _aimDir * bulletScript.TravelSpeed;

        bulletScript.AmountDamage = dmgAmt;
    }

    /// <summary>
    /// The Tank and Robot would need to override this since all it'd be doing is rotating the turret or torso.
    /// </summary>
    /// <param name="enemyRef">The object that this AI is facing toward.</param>
    public virtual void FaceTowardEnemy(GameObject enemyRef) {
        var pos = enemyRef.transform.position;
        transform.LookAt(new Vector3(pos.x, transform.position.y, pos.z));
    }

    public virtual void Spawn_ShellCasing() {
        // ASSUMES the spawnspot is the first childe of the gameobject.
        Vector3 ejectPos = transform.GetChild(0).position - transform.right*.1f;
        Quaternion ejectRot = transform.GetChild(0).rotation;
        Vector3 ejectInThisDir = transform.up - transform.forward - transform.right;
        var thisShotCasing = Instantiate(shellCasing, ejectPos, ejectRot);
        thisShotCasing.GetComponent<Rigidbody>().velocity =
            ejectInThisDir.normalized * 5f;
        thisShotCasing.GetComponent<Lifetime>().doIDespawn = true;
        thisShotCasing.GetComponent<Lifetime>().timeToLive = 3f;
    }

    protected void SetActive_MGun(bool isStartingFire) {
        if (isStartingFire) {
            //Debug.Log("EngageEnemy Diags: Setting machine gun SFX to start.");
            gunShot.Play(); // with the machine gun, the audio is supposed to loop.
            globalControl.Remember_AudioClip(gunShot);
            isMchnGn_Firing = true;
        }
        else {
            //Debug.Log("EngageEnemy Diags: Setting machine gun SFX to stop.");
            gunShot.Stop();
            isMchnGn_Firing = false;
        }
    }

    protected void DecommissionMachineGun() {
        gunShot.Stop();
        isMchnGn_Firing = false;
        gunShot.enabled = false;
    }

    public void DecommissionFlamethrower() {
        flameSettings.Emission.Stop();
        flameSettings.Trigger.enabled = false;
    }

    /// <summary>
    /// Activate the flamethrower's particle system, turn on its sound, and check for enemies within the effective area.
    /// </summary>
    /// <param name="isActivating">Whether the NPC is powering the flamethrower on or off.</param>
    public void SetFlamethrower_Firing(bool isActivating) {
        //Debug.Log($"{gameObject.name}: setting flamethrower to fire: {isActivating}");
        flameSettings.IsFlaming = isActivating;
        flameSettings.Trigger.enabled = isActivating;
        flameSettings.Trigger.isDamaging = isActivating;
        if (isActivating && _currentFire == null) {
            var projPos = flameSettings.Trigger.gameObject.transform;
            _currentFire = Instantiate(flameSettings.Emission, projPos.position, Quaternion.Euler(Vector3.zero), projPos);
            _currentFire.transform.localScale = new Vector3(.2f, .2f, .2f);
            _currentFire.transform.localRotation = Quaternion.Euler(Vector3.zero);
        }
        if (isActivating) {
            _currentFire.Play();
            gunShot.Play();
            globalControl.Remember_AudioClip(gunShot);
        }
        else if (_currentFire != null) {// this shouldn't run if _currentFire is null, but an extra check doesn't hurt.
            _currentFire.Stop(false, ParticleSystemStopBehavior.StopEmitting);
            gunShot.Stop();
        }
    }
}
