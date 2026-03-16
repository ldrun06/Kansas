using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static TMPro.SpriteAssetUtilities.TexturePacker_JsonArray;

public class RobotEngageEnemy : EngageEnemy
{
    [SerializeField] private Transform targetAtSameHeight;
    [SerializeField] private Transform torso;
    [SerializeField] private Transform gunLeft;
    [SerializeField] private Transform rotatorLeft;
    [SerializeField] private Transform gunRight;
    [SerializeField] private Transform rotatorRight;
    [SerializeField] private float framesBetweenMuzzleflashes;

    [Tooltip("Activates when enemy is close enough.")]
    [SerializeField] private float flamethrowerDistance;
    [SerializeField] private bool isFlamethrowerFiring;

    private RobotHealth robotHealth;

#pragma warning disable 0414
    private float currentGunRotation;
#pragma warning restore 0414

    public bool isInFlameMode;
    public override void Fight_UpdateFrame(GameObject enemyRef) {
        _targetRef = enemyRef;
        // face just the torso toward target
        FaceTowardEnemy(enemyRef);
        if (_aimAtObj == null) {
            Init_AimAtObj();
        }
        OffsetAim();
        _aimDir = -1 * (projectilePos.position - _aimAtObj.transform.position + _aimOffset);
        //if (++frameCount % FiringInterval == 0) {
        //    frameCount = 0;
        //    FireAShot();
        //    Spawn_ShellCasing();
        //}
        if (++frameCount % FiringInterval == 0) {
            frameCount = 0;
            if (!isInFlameMode) {
                //Debug.Log("RobotEngageEnemy Diags: instantiating projectile.");
                if (robotHealth.LeftGunFunctional) {
                    InstantiateProjectile(gunLeft);
                    //Debug.Log($"RobotEngageEnemy Diags: {gunLeft.name} is firing.");
                }
                if (robotHealth.RightGunFunctional) {
                    InstantiateProjectile(gunRight);
                    //Debug.Log($"RobotEngageEnemy Diags: {gunRight.name} is firing.");
                }
            }
            if (!robotHealth.LeftGunFunctional && !robotHealth.RightGunFunctional)//NPCs cannot regain health in this game.
                DecommissionMachineGun();
        }
    }

    // Start is called before the first frame update
    void Start()
    {
        currentGunRotation = 0f;
        gameObject.TryGetComponent_HardCodedErrorMsg<RobotHealth>(out robotHealth);
    }

    // Update is called once per frame
    void Update() {
        if (Engaged) {
            isInFlameMode = CheckWithinFlamethrowerDistance();
            if (isInFlameMode) {
                if (!isFlamethrowerFiring) {
                    SetFlamethrower(isSettingActive: true);
                    SetActive_MGun(isStartingFire: false);
                }
            }
            else {
                if (isFlamethrowerFiring) {
                    SetFlamethrower(isSettingActive: false);
                }
                if (!isMchnGn_Firing) {
                    StartCoroutine(MuzzleFlashSpawner());
                    if (robotHealth.LeftGunFunctional) StartCoroutine(MGunRotator(rotatorLeft));
                    if (robotHealth.RightGunFunctional) StartCoroutine(MGunRotator(rotatorRight));
                    SetActive_MGun(isStartingFire: true);
                }
            }
        }
        else {
            if (isMchnGn_Firing) {
                SetActive_MGun(isStartingFire: false);
                _targetRef = null;
                Destroy(_aimAtObj);
                _aimAtObj = null;
            }
            if (isFlamethrowerFiring)
                SetFlamethrower(isSettingActive: false);
        }
    }

    private bool CheckWithinFlamethrowerDistance() {
        if (_targetRef != null) {
            return Vector3.Distance(_targetRef.transform.position, transform.position) <= flamethrowerDistance;
        }
        return false;
    }

    private void SetFlamethrower(bool isSettingActive) {
        isFlamethrowerFiring = isSettingActive;
        SetFlamethrower_Firing(isSettingActive);
    }

    private IEnumerator MuzzleFlashSpawner() {
        float frames;
        while (Engaged && !isInFlameMode) {
            frames = framesBetweenMuzzleflashes;
            while (frames-- > 0){
                yield return null;
            }
            if (Engaged) {// it's possible 'Engaged' changed in between flashes
                if (robotHealth.LeftGunFunctional) Spawn_MuzzleFlash(gunLeft);
                if (robotHealth.RightGunFunctional) Spawn_MuzzleFlash(gunRight);
            }
        }
    }

    private IEnumerator MGunRotator(Transform t) {
        while (Engaged && !isInFlameMode) {
            Quaternion rotation90Deg = Quaternion.LookRotation(t.parent.forward, t.right);
            yield return t.Slerp_Transform(rotation90Deg, .5f);
        }
        t.localRotation = Quaternion.Euler(0, 0, 0);
    }

    private void Spawn_MuzzleFlash(Transform gun) {
        if (gun.gameObject.TryGetComponent<ParticleSystem>(out ParticleSystem ps)) {
            ps.Play();
        }
    }

    public override void FaceTowardEnemy(GameObject enemyRef) {
        targetAtSameHeight.position = new Vector3(enemyRef.transform.position.x, torso.transform.position.y, enemyRef.transform.position.z);

        torso.LookAt(targetAtSameHeight);
    }
}
