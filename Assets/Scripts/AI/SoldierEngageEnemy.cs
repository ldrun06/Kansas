using UnityEngine;
using UnityEngine.Animations.Rigging;

public class SoldierEngageEnemy : EngageEnemy
{
    public MultiAimConstraint aimConstraint;
    public GameObject weaponData;
    public GlobalControl GlobalControl;

    private RigBuilder rigBuilder;
    private int _animIDEngaged;
    private Animator _animator;

    /// <summary>
    /// Indicates whether the AI's aim constraint needs to be set.
    /// </summary>
    private bool aimingAtEnemy;
    // Start is called before the first frame update
    void Start()
    {
        Initialize_Fields();
        _animator = GetComponent<Animator>();
        rigBuilder = GetComponent<RigBuilder>();
        _animIDEngaged = Animator.StringToHash("Engaged");
        gunShot = weaponData.GetComponent<AudioSource>();
    }

    // Update is called once per frame
    void Update()
    {
        // Animation constraints have to be adjusted from the Update() method or from Coroutines called by Update()
        if (Engaged) { // Engaged is set externally
            if (!aimingAtEnemy) { 
                // by now, _enemyRef and _aimAtObj will have been updated by Fight()
                SetAimingTarget(_aimAtObj);
            }
        }
        else if (gunShot.isPlaying || aimingAtEnemy) { // still aiming so we have to set the target to null.
            SetAimingTarget(null);
            if (IsFlmThwr)
                SetFlamethrower_Firing(false);
            if (isMchnGn)
                SetActive_MGun(false);
        }
    }

    public override void Fight_UpdateFrame(GameObject targetRef) { 
        _targetRef = targetRef;
        // stay facing toward target, aim chest bone at him, then shoot
        FaceTowardEnemy(targetRef);

        if (_aimAtObj == null)
            Init_AimAtObj();

        OffsetAim();
        _aimDir = -1 * (projectilePos.position - _aimAtObj.transform.position + _aimOffset);
        _animator.SetBool(_animIDEngaged, true);
        if (!IsFlmThwr && (++frameCount % FiringInterval == 0)) {
            frameCount = 0;
            BeginFiringRound();
            Spawn_ShellCasing();
        }
        else if (IsFlmThwr && !flameSettings.IsFlaming) {
            SetFlamethrower_Firing(true);
        }
        else if (isMchnGn && !isMchnGn_Firing)
            SetActive_MGun(true);
    }

    public void SetAimingTarget(GameObject aimAtObj) {
        if (aimAtObj == null) { // we're disengaging
            aimingAtEnemy = false;
            Destroy(_aimAtObj);
            _aimAtObj = null;
            _animator.SetBool(_animIDEngaged, false);
        }
        else { // we're engaging a target.
            aimingAtEnemy = true;
            _animator.SetBool(_animIDEngaged, true);
        }
        _animator.enabled = false;

        var data = aimConstraint.data.sourceObjects;
        data.SetTransform(0, aimingAtEnemy ? aimAtObj.transform : null);
        aimConstraint.data.sourceObjects = data;

        _animator.enabled = true;
        rigBuilder.Build();
    }

    private void BeginFiringRound() {
        AnimatorStateInfo animStateInfo = _animator.GetCurrentAnimatorStateInfo(0);
        if (animStateInfo.IsName("FiringAtEnemy")) {
            FireAShot();
        }
    }

    public override void Spawn_ShellCasing() {
        AnimatorStateInfo animStateInfo = _animator.GetCurrentAnimatorStateInfo(0);
        if (animStateInfo.IsName("FiringAtEnemy")) {
            // this needs the ejectorPos object to be the second childe of the weapon
            Vector3 ejectPos = weaponData.transform.GetChild(1).position;
            Quaternion ejectRot = weaponData.transform.GetChild(1).rotation;
            if (shellCasing != null) {
                var thisShotCasing = Instantiate(shellCasing, ejectPos, ejectRot);
                thisShotCasing.GetComponent<Rigidbody>().velocity =
                    (ejectPos - weaponData.transform.position).normalized * 2.5f;
                thisShotCasing.GetComponent<Lifetime>().doIDespawn = true;
                thisShotCasing.GetComponent<Lifetime>().timeToLive = 3f;
            }
        }
    }

    private void OnDrawGizmos() {
        if (_aimAtObj != null) {
            Gizmos.color = new Color(1f, 0f, 1f, 0.35f);
            Gizmos.DrawSphere(_aimAtObj.transform.position, .25f);
        }
    }
}
