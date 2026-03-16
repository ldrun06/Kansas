using StarterAssets;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Animations.Rigging;

public class Weapons : MonoBehaviour {
    private Animator _anim;
    private StarterAssetsInputs _input;
    private List<WeaponScript> weaponScripts;
    public int currIndex;
    private RigBuilder rigBuilder;
    private ThirdPersonController _controller;
    private GrenAim grenAim;
    private GunAimer gunAimer;
    
    private int frameCount; // for enforcing the rate of fire.
    public bool DoesSargeFireThisFrame;
    public bool IsSargeRaisingOrLoweringGun;
    [SerializeField] private float numFramesToLerpAimLayerWeight;
    private int aimLayerIndex;
    private int _animIDMortarFire;
    private int _animIDDepositMine;
    /// <summary>
    /// used to prevent duplicate dummy projectiles from hovering over mortar.
    /// </summary>
    private bool isPreppingMortar;
    /// <summary>
    /// for preventing unnecessary accesses to the flamethrower particle system.
    /// </summary>
    private bool _isFlaming;
    /// <summary>
    /// For convenient checking if the flamethrower's emitter is currently parented to the
    /// flamethrower's ProjectilePos object.
    /// </summary>
    private bool _isFlamethrowerEquipped;
    [SerializeField] private ParticleSystem flamethrowerEmission;
    [SerializeField] private GameObject flamethrowerPack;
    [SerializeField] private GameObject crossHair3rdPersonTemplate;
    [SerializeField] private GlobalControl GlobalControl;
    private GameObject lastFramesCrosshair;
    private Inventory inventory;
    private Dictionary<string, int> pickupAmts;

    public FlamethrowerTrigger flamethrower_DamageScript;
    public Transform projTransform;
    public MultiAimConstraint hipAimConstraint;
    public TwoBoneIKConstraint ik_left;
    public GameObject CurrWeapon;
    public List<GameObject> weaponObjects;
    public GameObject casing;
    public GameObject bullet;
    [SerializeField] private float bulletLifetime;
    [SerializeField] private float smokingProjLifetime;
    [SerializeField] private int firingInterval_m16a1;
    [SerializeField] private int firingInterval_sniperRifle;
    [SerializeField] private int firingInterval_shotgun;
    [SerializeField] private int firingInterval_mGun;
    [SerializeField] private int firingInterval_grenLauncher;
    [SerializeField] private int firingInterval_mortLauncher;
    [SerializeField] private int firingInterval_flamethrower;
    [SerializeField] private int firingInterval_bazooka;
    [SerializeField] private int firingInterval_minesweeper;
    public List<GameObject> shots;
    public GameObject smokingProjectile;
    [SerializeField] private float grenLauncherAmmoSpeed;
    [SerializeField] private float smokingProjSpeed;
    public bool IsHoldingGrenade;

    public bool isFiring;
    [Tooltip("How long before mortar rounds drop to the ground.")]
    public float MortarRoundDelay;

    [SerializeField] private GameObject audioLooper;
    private AudioSource machineGunLoop;
    private AudioSource flamethrowerLoop;
    public AudioClips audioClips;

    [Header("Mines")]
    private GameObject explIndicator;
    private Vector3 PlaceToLayExpl;
    [SerializeField] private GameObject MineExample;
    [SerializeField] private GameObject tntExample;
    [Tooltip("The mine spawns this height above the raycast hit. Then it falls to where it will sit. This is so the trigger is not accidentally hit when the mine is first spawned.")]
    [SerializeField] private float minMineDropDistance;
    [SerializeField] private float maxMineDropDistance;
    [SerializeField] private float forwardMinePlacementDistance;
    private bool isExplPlantingProgressBarActive;
    private GameObject explosiveObjToPlant;
    [System.Serializable]
    public class AudioClips {
        [SerializeField] public AudioClip m16a1;
        [SerializeField] public AudioClip sniperRifle;
        [SerializeField] public AudioClip shotgun;
        [SerializeField] public AudioClip machineGun;
        [SerializeField] public AudioClip grenLauncher;
        [SerializeField] public AudioClip mortLauncher;
        [SerializeField] public AudioClip flamethrower;
        [SerializeField] public AudioClip bazooka;
        [SerializeField] public AudioClip minesweeper;
        [SerializeField] public AudioClip tnt;
    }
    // Start is called before the first frame update
    void Start()
    {
        var audios = audioLooper.GetComponents<AudioSource>();
        machineGunLoop = audios[0];
        flamethrowerLoop = audios[1];

        inventory = GetComponent<Inventory>();
        grenAim = GetComponent<GrenAim>();
        if (!TryGetComponent<GunAimer>(out gunAimer))
            Debug.LogError($"{gameObject.name}: I need a GunAimer component!");
        _controller = GetComponent<ThirdPersonController>();
        rigBuilder = GetComponent<RigBuilder>();
        _input = GetComponent<StarterAssetsInputs>();
        _anim = GetComponent<Animator>();
        aimLayerIndex = _anim.GetLayerIndex("Upper Body");
        weaponScripts = new List<WeaponScript>() { // the order matters. It must match the list of gameobjects in the scene view.
            new WeaponScript("m16a1", false, WeaponScript.ProjectileType.Bullet, firingInterval_m16a1, audioClips.m16a1),
            new WeaponScript("sniper-rifle", false, WeaponScript.ProjectileType.Bullet, firingInterval_sniperRifle, audioClips.sniperRifle),
            new WeaponScript("shotgun", false, WeaponScript.ProjectileType.Shot, firingInterval_shotgun, audioClips.shotgun),
            new WeaponScript("machine-gun", false, WeaponScript.ProjectileType.Bullet, firingInterval_mGun, audioClips.machineGun),
            new WeaponScript("gren-launcher", false, WeaponScript.ProjectileType.Smoking, firingInterval_grenLauncher, audioClips.grenLauncher),
            new WeaponScript("mort-launcher", true, WeaponScript.ProjectileType.Smoking, firingInterval_mortLauncher, audioClips.mortLauncher),
            new WeaponScript("flamethrower", false, WeaponScript.ProjectileType.NotApplicable, firingInterval_flamethrower, audioClips.flamethrower),
            new WeaponScript("bazooka", false, WeaponScript.ProjectileType.Smoking, firingInterval_bazooka, audioClips.bazooka),
            new WeaponScript("minesweeper", true, WeaponScript.ProjectileType.NotApplicable, firingInterval_minesweeper, audioClips.minesweeper),
            new WeaponScript("mines", true, WeaponScript.ProjectileType.NotApplicable, firingInterval_minesweeper, audioClips.minesweeper),
            new WeaponScript("tnt", true, WeaponScript.ProjectileType.NotApplicable, firingInterval_minesweeper, audioClips.tnt)
        };
        pickupAmts = new Dictionary<string, int>() {
            { "m16a1", 30 },
            { "sniper-rifle", 10 },
            { "shotgun", 10 },
            { "machine-gun", 75 },
            { "gren-launcher", 6 },
            { "mort-launcher", 3 },
            { "flamethrower", 150 },
            { "bazooka", 4 },
            { "minesweeper", 1 },
            { "gren", 10 },
            { "mines", 5 },
            { "tnt", 2 }
        };
        currIndex = 0; // start out with the m16a1
        frameCount = -1;
        CurrWeapon = weaponObjects[currIndex];
        Update_WeaponIcon(CurrWeapon.name);
        SetGrip(CurrWeapon, weaponScripts[currIndex]);
        CurrWeapon.SetActive(true);
        _animIDMortarFire = Animator.StringToHash("MortarFire");
        _animIDDepositMine = Animator.StringToHash("DepositMine");
        GlobalControl.GrenCnt.text = $"{inventory.Check_AmmoQuantity_RemoveIfOut("gren")}";
        GlobalControl.ammoCnt.text = $"{inventory.Check_AmmoQuantity_RemoveIfOut(weaponScripts[currIndex].Name)}";
    }

    // Update is called once per frame
    void Update() {
        RemoveOldCrosshair();
        SetThirdPersonCrosshair_IfFiring();
        SargeHolds_GrenadeXORWeapon();
        isFiring = _input.fire;
        MineLayingCheck();
        CountFrames_WhileFireBttnIsPressed(weaponScripts[currIndex].FiringInterval);

        if (_isFlaming && Time.frameCount % 15 == 0) { // if flamethrower is firing, reduce its ammo by one every so-often.
            var amt = inventory.UpdateInventory("flamethrower", -1);
            Update_AmmoDisplay(inventory.Check_AmmoQuantity_RemoveIfOut("flamethrower"));
            if (amt <= 0) {
                TossAside_CurrWeapon();
                CycleWeapon("isBackward");
            }
        }

        if (_input.cycleWeaponDir.y != 0) {
            if (!_controller.aimSettings.IsAiming) {
                CycleWeapon(_input.cycleWeaponDir.y < 0 ? "forward" : "backward");
            }
        }
        if (_input.fire) {
            SendMessage("OnApplicationFocus", true);
            if (_controller.Speed > 2f) {
                LerpAimLayerWeight(0.0f);
                if (hipAimConstraint.weight > .9f) {
                    SetActiveHipAimConstraint(false);
                }
            }
            switch (weaponScripts[currIndex].Name) {
                case "minesweeper":
                    if (_controller.IsSargeInRightPostureForFiring) {
                        _controller.SetPlayerEncumbered("minesweeper", true);
                        var sweeper = weaponObjects[currIndex];
                        sweeper.SetActive(true);
                        sweeper.GetComponent<Minesweeper>().Set_Sweeping(true);
                        // 'play on awake' is actually applicable here because the object 'awakens' when
                        // the object is set to active via a script.
                    }
                    break;
                case "mines":
                    if (_controller.IsSargeInRightPostureForFiring && inventory.Check_IfWeaponPresent(weaponScripts[currIndex].Name)) {
                        _controller.SetActive_SpecifiedPlayerActions(isSettingActive: false,
                            "Move", "Look", "Jump", "Sprint", "Crouch", "Prone", "Action", "Grenade", "CycleWeapon", "Fire", "FireRelease", "Aim");
                        _controller.SetPlayerEncumbered("mines", true);
                        _controller.IsPlantingExpl = true;
                        _anim.SetBool(_animIDDepositMine, true);
                        explosiveObjToPlant = MineExample;
                        PlaceToLayExpl = Get_Pos_OfExplPlacement();
                        ToggleExplIndicator(isTurningOn: true);
                    }
                    break;
                case "tnt":
                    if (_controller.IsSargeInRightPostureForFiring && inventory.Check_IfWeaponPresent(weaponScripts[currIndex].Name)) {
                        _controller.SetActive_SpecifiedPlayerActions(isSettingActive: false,
                            "Move", "Look", "Jump", "Sprint", "Crouch", "Prone", "Action", "Grenade", "CycleWeapon", "Fire", "FireRelease", "Aim");
                        _controller.SetPlayerEncumbered("mines", true);
                        _controller.IsPlantingExpl = true;
                        _anim.SetBool(_animIDDepositMine, true);
                        explosiveObjToPlant = tntExample;
                        PlaceToLayExpl = Get_Pos_OfExplPlacement();
                        ToggleExplIndicator(isTurningOn: true);
                    }
                    break;
                case "mort-launcher":
                    if (_controller.IsSargeInRightPostureForFiring) {
                        _controller.SetPlayerEncumbered("mort-launcher", true);
                        if (!grenAim.AimMode) grenAim.PlaceCameraForAimingExplosives(isSettingToAim: true);
                        _controller.ToggleCamera_ClampRestrictions(isNormal: false, grenAim.StaticCameraXRotation, grenAim.StaticCameraXRotation);
                        SpawnDummyProjectile_InSargesHands();
                        weaponObjects[currIndex].SetActive(true);
                    }
                    break;
                case "m16a1":
                case "sniper-rifle":
                case "shotgun":
                case "gren-launcher":
                case "bazooka":
                    //Debug.Log($"{gameObject.name}: detecting 'fire' input for m16, sniperRifle, shotgun, grenLauncher or bazooka.");
                    ShootWhileFireIsPressed(weaponScripts[currIndex]);
                    break;
                case "machine-gun":
                    if (!machineGunLoop.isPlaying)
                        machineGunLoop.Play();
                    ShootWhileFireIsPressed(weaponScripts[currIndex]);
                    break;
                case "flamethrower":
                    if (!flamethrowerLoop.isPlaying)
                        flamethrowerLoop.Play();
                    ShootWhileFireIsPressed(weaponScripts[currIndex]);
                    break;
                default:
                    Debug.LogError("How did you get here? No recognized weapon is equipped.");
                    break;
            }
        }
        else if (_input.fireRelease) {
            frameCount = -1;
            if (flamethrowerLoop.isPlaying)
                flamethrowerLoop.Stop();
            if (machineGunLoop.isPlaying)
                machineGunLoop.Stop();

            if (string.Compare("mort-launcher", weaponScripts[currIndex].Name, System.StringComparison.CurrentCultureIgnoreCase) == 0) {
                //Sarge is immobilized in ThirdPersonController.cs. Firing is also re-enabled via a Coroutine.
                _controller.SetActive_SpecifiedPlayerActions(isSettingActive: false, "Fire", "FireRelease");
                StartCoroutine(Reenable_Actions_WhenAnimBool_IsFalse(_animIDMortarFire, "Fire", "FireRelease"));
                StartCoroutine(ResetCameraToNormalWhenAnimBoolIsFalse(_animIDMortarFire));
                _controller.ToggleCamera_ClampRestrictions(true);
                InstantiateProjectile_AndUpdateAmmo(WeaponScript.ProjectileType.Smoking);
            }
            else if (_isFlaming) {
                SetFlamethrower_Firing(false);
            }
            else if (string.Compare("minesweeper", weaponScripts[currIndex].Name, System.StringComparison.OrdinalIgnoreCase) == 0)
                CurrWeapon.GetComponent<Minesweeper>().Set_Sweeping(false);
            _input.fireRelease = false;
        }
        else if (!IsHoldingGrenade && string.Compare(_controller.CurrentCumbersomeWeaponEquipped, "mines", System.StringComparison.OrdinalIgnoreCase) != 0){
            // not firing nor gren aiming. Mort-launcher and minesweeper aren't supposed to be visible. An animEvent is supposed to take care of all this when the Player is done laying a mine.
            if (hipAimConstraint.weight > .9f)
                SetActiveHipAimConstraint(false);
            _controller.SetPlayerEncumbered("", false);
            weaponObjects[currIndex].SetActive(!weaponScripts[currIndex].OnlyVisWhenFiring);
            //Debug.Log("Set player to unencumbered.");
            LerpAimLayerWeight(0f);
        }
    }

    private IEnumerator Reenable_Actions_WhenAnimBool_IsFalse(int animID, params string[] actionNames) {
        _anim.SetBool(animID, true);
        yield return null;// maybe wait one frame so the bool is as expected at thwe beginning? No, that's not the cause of this issue.
        yield return new WaitUntil(() => _anim.GetBool(animID) == false);
        Debug.Log("Weapons Diags: Re-enabling some player actions");
        _controller.SetActive_SpecifiedPlayerActions(isSettingActive: true, actionNames);
    }

    private IEnumerator ResetCameraToNormalWhenAnimBoolIsFalse(int animID) { 
        yield return new WaitUntil(() => _anim.GetBool(animID) == false);
        Debug.Log("Weapons Diags: resetting camera to normal gameplay positions, ignoring rotation clamps.");
        grenAim.PlaceCameraForAimingExplosives(isSettingToAim: false);
    }

    private void LateUpdate() {
        // it's annoying that I always have to set inputs to false via a script.
        //_input.cycleWeaponDir.x = 0f;
        //_input.cycleWeaponDir.y = 0f;
    }

    private void SetGrip(GameObject weapon, WeaponScript wScript) {
        // we assume that the front grip is the first child of the weapon object.
        _anim.enabled = false;
        Transform frontGrip = weapon.transform.GetChild(0);
        ik_left.data.target = frontGrip;

        _anim.enabled = true;
        rigBuilder.Build();
    }

    private void ChangeIndex(string isForward) {
        //Debug.Log("AdvanceIndex: " + isForward);
        if (string.Equals("forward", isForward, System.StringComparison.OrdinalIgnoreCase))
            currIndex = (currIndex + 1) % weaponScripts.Count;
        else
            currIndex = (currIndex == 0) ? weaponScripts.Count - 1 : currIndex - 1;
        if (currIndex < 0) {
            currIndex = weaponScripts.Count - 1;
        }
    }

    public void CycleWeapon(string isForward) {
        if (_controller.aimSettings.IsAiming)// obviously, you can't switch weapons while you're aiming.
            return;
        ChangeIndex(isForward);
        string name = weaponScripts[currIndex].Name;

        if (!inventory.Check_IfWeaponPresent(name)) {  // out of ammo, or weapon not picked up yet
            while (currIndex != 0 && !inventory.Check_IfWeaponPresent(name)){
                ChangeIndex(isForward); // keep proceeding until either m16a1 or a weapon with ammo is found.
                name = weaponScripts[currIndex].Name;
            }
        }
        Update_AmmoDisplay(inventory.Check_AmmoQuantity_RemoveIfOut(weaponScripts[currIndex].Name));
        CurrWeapon.SetActive(false);
        CurrWeapon = weaponObjects[currIndex];
        SetGrip(CurrWeapon, weaponScripts[currIndex]);
        CurrWeapon.SetActive(!weaponScripts[currIndex].OnlyVisWhenFiring);
        if (string.Compare(CurrWeapon.name, "flamethrower", System.StringComparison.OrdinalIgnoreCase) == 0) {
            Get_FlamethrowerReady(true);
        }
        else if (_isFlamethrowerEquipped) {
            Get_FlamethrowerReady(false);
        }
        Update_WeaponIcon(CurrWeapon.name);
        _input.cycleWeaponDir = Vector2.zero;

        if (string.Compare(CurrWeapon.name, "sniper-rifle", System.StringComparison.OrdinalIgnoreCase) != 0)
            GlobalControl.ShutOff_CrosshairSniping();
    }

    /// <summary>
    /// Starts the process of updating the inventory, given a weapon name.
    /// </summary>
    /// <param name="weaponName">String that identifies the weapon that is getting more ammo.</param>
    public void Pickup_Ammo(string weaponName) {
        var newAmt = inventory.UpdateInventory(weaponName, pickupAmts[weaponName]);
        if (string.Compare("gren", weaponName, System.StringComparison.OrdinalIgnoreCase) == 0)
            Update_GrenDisplay(newAmt);
        else if (string.Compare(CurrWeapon.name, weaponName, System.StringComparison.OrdinalIgnoreCase) == 0)
            Update_AmmoDisplay(newAmt);
    }

    private void Update_AmmoDisplay(int amt) {
        GlobalControl.ammoCnt.text = $"{amt}";
    }

    private void Update_WeaponIcon(string name) {
        Sprite icon = null;
        switch (name.ToLower()) {
            case "m16a1":
                icon = GlobalControl.FactionSprites.m16a1Sprites[FactionHelper.Global_PlayerFactionSelection];
                break;
            case "sniper-rifle":
                icon = GlobalControl.FactionSprites.sniperRifleSprites[FactionHelper.Global_PlayerFactionSelection];
                break;
            case "shotgun":
                icon = GlobalControl.FactionSprites.shotgunSprites[FactionHelper.Global_PlayerFactionSelection];
                break;
            case "machine-gun":
                icon = GlobalControl.FactionSprites.mgunSprites[FactionHelper.Global_PlayerFactionSelection];
                break;
            case "gren-launcher":
                icon = GlobalControl.FactionSprites.grenLauncherSprites[FactionHelper.Global_PlayerFactionSelection];
                break;
            case "mort-launcher":
                icon = GlobalControl.FactionSprites.mortLauncherSprites[FactionHelper.Global_PlayerFactionSelection];
                break;
            case "flamethrower":
                icon = GlobalControl.FactionSprites.flamethrowerSprites[FactionHelper.Global_PlayerFactionSelection];
                break;
            case "bazooka":
                icon = GlobalControl.FactionSprites.bazookaSprites[FactionHelper.Global_PlayerFactionSelection];
                break;
            case "minesweeper":
                icon = GlobalControl.FactionSprites.minesweeperSprites[FactionHelper.Global_PlayerFactionSelection];
                break;
            case "mine":
                icon = GlobalControl.FactionSprites.mineSprites[FactionHelper.Global_PlayerFactionSelection];
                break;
            case "tnt":
                icon = GlobalControl.FactionSprites.tntSprites[FactionHelper.Global_PlayerFactionSelection];
                break;
            default:
                Debug.LogError("An improper weapon name was passed while updating the weapon icon.");
                break;
        }
        GlobalControl.WpnIcon.sprite = icon;
    }

    private void Update_GrenDisplay(int amt) {
        GlobalControl.GrenCnt.text = $"{amt}";
    }

    private void Spawn_MuzzleFlash() {
        if (inventory.Check_AmmoQuantity_RemoveIfOut(weaponScripts[currIndex].Name) <= 0)
            return;
        // ASSUMES the projectilePos object to be the third childe of the weapon
        var proj = CurrWeapon.transform.GetChild(2);
        if (proj.gameObject.TryGetComponent<ParticleSystem>(out ParticleSystem ps)) {
            ps.Play();
        }
    }

    private void SpawnShellCasing() {
        if (inventory.Check_AmmoQuantity_RemoveIfOut(weaponScripts[currIndex].Name) <= 0)
            return;
        // ASSUMES the ejectorPos object to be the second childe of the weapon
        Vector3 ejectPos = CurrWeapon.transform.GetChild(1).position;
        Quaternion ejectRot = CurrWeapon.transform.GetChild(1).rotation;
        var thisShotCasing = Instantiate(casing, ejectPos, ejectRot);
        thisShotCasing.GetComponent<Rigidbody>().velocity =
            (ejectPos - CurrWeapon.transform.position).normalized * 2.5f;
        thisShotCasing.GetComponent<Lifetime>().doIDespawn = true;
        thisShotCasing.GetComponent<Lifetime>().timeToLive = 3f;
    }

    /// <summary>
    /// Meant to be paired with the bool: 'IsSargeRaisingOrLoweringGun'. 
    /// </summary>
    /// <param name="goal"></param>
    private void LerpAimLayerWeight(float goal) {
        float oppositeGoal = 1f;
        if (goal == 1f)
            oppositeGoal = 0f;
        float currWeight = _anim.GetLayerWeight(aimLayerIndex);
        float lerpProportion = currWeight + 1f/numFramesToLerpAimLayerWeight;

        //Debug.Log($"{gameObject.name}: currweight is: {currWeight}.");
        if (currWeight != goal) {
            float targetWeightThisFrame;
            if (lerpProportion >= 1) {
                targetWeightThisFrame = goal;
                //Debug.Log($"{gameObject.name}: Done lerping aim layer weight. 'IsSargeRaisingOrLoweringGun' is now false.");
                IsSargeRaisingOrLoweringGun = false;
            }
            else {
                targetWeightThisFrame = Mathf.Lerp(oppositeGoal, goal, lerpProportion);
                //Debug.Log($"{gameObject.name}: Lerp aim layer weight from: {oppositeGoal} to: {goal} by: {lerpProportion}. 'IsSargeRaisingOrLoweringGun' is true.");
                IsSargeRaisingOrLoweringGun = true;
            }
            _anim.SetLayerWeight(aimLayerIndex, targetWeightThisFrame);
        }
    }

    private void SetActiveHipAimConstraint(bool isActivating) {
        _anim.enabled = false;
        hipAimConstraint.weight = isActivating ? 1f : 0f;
        _anim.enabled = true;
        rigBuilder.Build();
    }

    private void CountFrames_WhileFireBttnIsPressed(int frameInterval) {// on fireRelease, it's supposed to reset the frameCount to -1
        if (_input.fire && !IsSargeRaisingOrLoweringGun) {
            frameCount++;
            if ((frameCount % frameInterval == 0)) {
                DoesSargeFireThisFrame = true;
                frameCount = 1;
                //Debug.Log($"{gameObject.name}: ROF method sets 'DoesSargeFireThisFrame' to true");
            }
            else {
                //Debug.Log($"{gameObject.name}: ROF method sets 'DoesSargeFireThisFrame' to false");
                DoesSargeFireThisFrame = false;
            }
            //Debug.Log($"{gameObject.name}: ROF method is at end point of loop. Framecount is: {frameCount}");
        }
    }

    private void ShootWhileFireIsPressed(WeaponScript currWeaponScript) {
        if (_controller.Speed <= 2f && !_controller.isCrouched && !_controller.isProne) {
            // he's already pointing rifle forward during sprint, crouch and prone
            LerpAimLayerWeight(1f);
            if (hipAimConstraint.weight < .9f) // constraints have odd behaviour that requires a value of .9 here
                SetActiveHipAimConstraint(true);
        }
        if ( 
            !IsSargeRaisingOrLoweringGun &&
            _controller.IsSargeInRightPostureForFiring
            ) { 
            if (DoesSargeFireThisFrame) {// pow pow!
                //Debug.Log($"{gameObject.name} is firing this frame.");
                if (currWeaponScript.Projectile_Type == WeaponScript.ProjectileType.Bullet ||
                    currWeaponScript.Projectile_Type == WeaponScript.ProjectileType.Shot) {
                    Spawn_MuzzleFlash();
                    SpawnShellCasing();
                }
                if (currWeaponScript.Projectile_Type != WeaponScript.ProjectileType.NotApplicable) {
                    InstantiateProjectile_AndUpdateAmmo(currWeaponScript.Projectile_Type);
                }
                else if (string.Compare(currWeaponScript.Name, "flamethrower", System.StringComparison.OrdinalIgnoreCase) == 0 &&
                    !_isFlaming) { // not firing flamethrower, but we should be now
                    SetFlamethrower_Firing(true);
                    Create_WeaponFireSound(); // for the start-up sfx of flamethrower
                }
            }
        }
    }

    private void InstantiateProjectile_AndUpdateAmmo(WeaponScript.ProjectileType type) {
        if (!inventory.Check_IfWeaponPresent(weaponScripts[currIndex].Name)) {  // don't shoot if Sarge has no ammo.
            if (string.Compare("mort-launcher", weaponScripts[currIndex].Name, System.StringComparison.OrdinalIgnoreCase) == 0)
                return; // an AnimEvent handles this for the mortar.
            TossAside_CurrWeapon();
            CycleWeapon("isBackward");
            return;
        }
        Create_WeaponFireSound();
        int newAmt = inventory.UpdateInventory(weaponScripts[currIndex].Name, -1);
        Update_AmmoDisplay(newAmt);
        // this ASSUMES the projectilePos object to be the third childe of the weapon
        // The mortar projectile isn't actually fired, it just holds still until fire is released.
        projTransform = _controller.aimSettings.IsAiming ?
            _controller.aimSettings.aimCam.transform :
            CurrWeapon.transform.GetChild(2).transform;
        Vector3 projPos = projTransform.position;
        Vector3 fireDirection = _controller.aimSettings.IsAiming ?
            _controller.aimSettings.aimCam.transform.forward :
            gunAimer.GetDir(projPos); // if aiming, he fires from camera. Else Sarge uses the GunAimer script (which uses a FieldOfView script)
        Quaternion projRot = projTransform.rotation;
        GameObject thisShot;
        if (type == WeaponScript.ProjectileType.Bullet || type == WeaponScript.ProjectileType.Shot) {
            thisShot = Instantiate(bullet, projPos, gameObject.transform.rotation);
            thisShot.TryGetComponent_LogErrorOtherwise<BulletScript>(out BulletScript bScript, "The bullet projectile object being instantiated needs a BulletScript component!");
            float bulletOrShotSpeed = bScript.TravelSpeed;
            if (string.Compare(weaponScripts[currIndex].Name, "sniper-rifle", System.StringComparison.OrdinalIgnoreCase) == 0)
                thisShot.GetComponent<BulletScript>().AmountedHealthAffected = 20f;
            thisShot.GetComponent<Rigidbody>().velocity =
                fireDirection * bulletOrShotSpeed;
            SetBulletDespawn(thisShot, bulletLifetime);
            Set_ShotOriginator(thisShot);

            //Some modifications if it's shot instead of bullet.
            if (type == WeaponScript.ProjectileType.Shot) {
                if (!thisShot.TryGetComponent<Renderer>(out Renderer shotRenderer))
                    Debug.LogError("The bullet obj needs a render.");
                shotRenderer.enabled = false;
                if (!thisShot.TryGetComponent<BulletScript>(out BulletScript shotBS))
                    Debug.LogError("The bullet obj needs a bullet script!");
                shotBS.AmountedHealthAffected = 20f;

                int seed = -1; // which of the balls from the shotgun shell is being spawned.
                foreach (GameObject g in shots) {
                    var spawnDiff = SpawnProjectileInHexagon(++seed);
                    var s = Instantiate(g, projPos + spawnDiff, projRot);
                    // Vector3 dir = s.transform.forward;
                    s.GetComponent<Rigidbody>().velocity =
                        fireDirection * bulletOrShotSpeed;
                    SetBulletDespawn(s, bulletLifetime);
                }
            }
        }
        else { // smoking projectiles such as gren launcher, mortar and bazooka.
            thisShot = Instantiate(smokingProjectile, projPos, projRot);
            if (weaponScripts[currIndex].Name.ToLower() == "mort-launcher") {
                if (_input.fireRelease) {
                    thisShot.GetComponent<Rigidbody>().velocity = Vector3.up * smokingProjSpeed;
                    thisShot.GetComponent<AudioSource>().PlayDelayed(3f);// whistling sound as it descends.
                    SetBulletDespawn(thisShot, 5f);
                    // fireRelease is set to false later in the Update() method.
                    grenAim.WhereMortarFallsFrom = grenAim.grenAimReticule.transform.position +
                        Vector3.up * 10f; // set it now because the reticule's position will be incorrect if Sarge moves.
                    grenAim.Invoke("DropMortarRoundFromSky", MortarRoundDelay);
                }
            }
            else { // bazooka and gren launcher
                var rb = thisShot.GetComponent<Rigidbody>();
                if (string.Compare(weaponScripts[currIndex].Name, "gren-launcher", System.StringComparison.OrdinalIgnoreCase) == 0) {
                    rb.useGravity = true;//the gren laucher's ammo moves in an arc, instead of straight across.
                    rb.velocity = fireDirection * grenLauncherAmmoSpeed;
                }
                else // bazooka or mort-launcher
                    rb.velocity = fireDirection * smokingProjSpeed;
                SetBulletDespawn(thisShot, smokingProjLifetime);
            }
            Set_ShotOriginator(thisShot);
        }
    }

    private void Set_ShotOriginator(GameObject bullet) {
        if (bullet.TryGetComponent<BulletScript>(out BulletScript script))
            script.HeWhoFiredMe = gameObject;
    }

    /// <summary>
    /// Should be called when the mort-launcher is equipped.
    /// </summary>
    private void SpawnDummyProjectile_InSargesHands() {
        if (isPreppingMortar) { // this is set by an AnimationEvent.
            isPreppingMortar = false;// don't let duplicates spawn by letting this if-block get called again
                                     // we ASSUME the fourth child of the mortar is the dummy projectile.
            var thisShot = CurrWeapon.transform.GetChild(3).gameObject;
            thisShot.SetActive(true);
            // projectile is supposed to drop down, despawn, then normal firing.
        }
    }

    /// <summary>
    /// This should be called before SetThirdPersonCrosshair_IfFiring. Needed to
    /// update the location of the crosshair as Sarge moves and fires.
    /// </summary>
    private void RemoveOldCrosshair() {
        if (lastFramesCrosshair != null) {
            Destroy(lastFramesCrosshair); // we need destroy() to make sure the crosshair disappears
            //when Sarge is not aiming.
        }
    }

    /// <summary>
    /// ASSUMES that the third childe of the weapon object is the ProjectilePos transform.
    /// (the point at which bullets are spawned). Only used when not aiming in first-person
    /// mode.
    /// </summary>
    private void SetThirdPersonCrosshair_IfFiring() {
        if (string.Compare(weaponScripts[currIndex].Name, "flamethrower", System.StringComparison.OrdinalIgnoreCase) == 0 ||
            string.Compare(weaponScripts[currIndex].Name, "minesweeper", System.StringComparison.OrdinalIgnoreCase) == 0 ||
            string.Compare(weaponScripts[currIndex].Name, "mines", System.StringComparison.OrdinalIgnoreCase) == 0 ||
            string.Compare(weaponScripts[currIndex].Name, "mort-launcher", System.StringComparison.OrdinalIgnoreCase) == 0 )
            return; // no 3rdP reticule if laying a mine, aiming a mort-launcher, firing flamethrower or using a minesweeper
        if (_input.fire && !_controller.aimSettings.IsAiming) {
            var ProjectilePos = CurrWeapon.transform.GetChild(2).transform;
            int hitLayersForCrosshair = (1 << 6) | (1 << 7) | (1 << 3); // Only hit 'Ground', 'People' or 'Player'
            if (Physics.Raycast(ProjectilePos.position - Vector3.up * .02f,
                transform.forward, out RaycastHit hit, 30f, hitLayersForCrosshair)) {
                Vector3 spawnHere = hit.point;
                Vector3 faceThisWay = hit.normal * -1f;
                spawnHere += faceThisWay * -.05f;// move it away from the surface slightly.
                var orientation = Quaternion.LookRotation(faceThisWay, Vector3.up);
                lastFramesCrosshair = Instantiate(crossHair3rdPersonTemplate, spawnHere, orientation);
                lastFramesCrosshair.SetActive(true);
            }
        }
    }

    private void SetBulletDespawn(GameObject thisShot, float ttl) {
        thisShot.GetComponent<Lifetime>().enabled = true;
        thisShot.GetComponent<Lifetime>().doIDespawn = true;
        thisShot.GetComponent<Lifetime>().timeToLive = ttl;
    }

    private Vector3 SpawnProjectileInHexagon(int seed) {
        switch (seed) {
            case 0:
                return new Vector3(0f, .06f, 0f);
            case 1:
                return new Vector3(.04f, .02f, 0f);
            case 2:
                return new Vector3(.04f, -.02f, 0f);
            case 3:
                return new Vector3(0f, -.06f, 0f);
            case 4:
                return new Vector3(-.04f, -.02f, 0f);
            case 5:
                return new Vector3(-.04f, .02f, 0f);
            default:
                return Vector3.zero;// in case I add more shots to the shotgun shell.
        }
    }

    /// <summary>
    /// Makes sure Sarge is only holding gren or weapon, never both.
    /// </summary>
    private void SargeHolds_GrenadeXORWeapon() {
        if (IsHoldingGrenade && CurrWeapon.activeSelf) {//we're starting to hold the grenade.
            // so we need to temporarily de-render the weapon
            CurrWeapon.SetActive(false);
            _controller.SetWeight_LeftHandIKPrivate(0f);
        }
        if (!IsHoldingGrenade && !CurrWeapon.activeSelf) {//we're done throwing the grenade.
            CurrWeapon.SetActive(true);
            _controller.SetWeight_LeftHandIKPrivate(1f);
        }
    }

    private void Set_IsHoldingGrenade(AnimationEvent ev) {// called at beginning and end of gren-throw anim.
        IsHoldingGrenade = ev.intParameter == 1; // anim event is first called with int==1, then int==0
        if (IsHoldingGrenade) {
            grenAim.SpawnDummyGrenade();
            grenAim.StartPhysicsScene();
        }
        else {
            grenAim.LaunchGren();
            grenAim.EndPhysicsScene();
        }
    }
    
    private void GetReadyToLaunchMortar(AnimationEvent animationEvent) {
        // make sure the anim event that calls this is at a later point in the animation, then the transition duration (%) that leads to that animEvent.
        // Example: If 'mortarAim''s animEvent is called at 30% of the way through, then the percentage (Found under 'Settings' in the Inspector window for the transition)
        // for the transition to 'mortarAim' should not overlap by more than 30%.
        _controller.SetActive_SpecifiedPlayerActions(isSettingActive: false, "Move", "Jump");// these are re-enabled in an AnimEvent in the mortar-fire anim, and in fireRelease.
        isPreppingMortar = true;
    }

    /// <summary>
    /// Sets the flamethrower pack active, and calls the method to set up the
    /// flamethrower emitter.
    /// </summary>
    /// <param name="isEquipping">Bool that determines whether we're equipping.</param>
    private void Get_FlamethrowerReady(bool isEquipping) {
        flamethrowerPack.SetActive(isEquipping);
        PutFlamethrowerEmitter_InPlace(isEquipping);
        
    }

    /// <summary>
    /// Activate the flamethrower's particle system and check for enemies within effective area.
    /// </summary>
    /// <param name="isActivating">Whether Sarge is powering the flamethrower off or turning it on.</param>
    private void SetFlamethrower_Firing(bool isActivating) {
        _isFlaming = isActivating;
        Debug.Log($"isFlaming being set to : {_isFlaming}.");
        flamethrower_DamageScript.enabled = isActivating;
        flamethrower_DamageScript.isDamaging = isActivating;
        if (isActivating) {
            flamethrowerEmission.Play();
        }
        else {
            flamethrowerEmission.Stop(false, ParticleSystemStopBehavior.StopEmitting);
        }
    }

    /// <summary>
    /// ASSUMES that the flamethrower's third child object is the ProjectilePos transform.
    /// The emitter can't be a child of the ProjectilePos to begin with, or else GlobalControl will
    /// set its material to something incorrect.
    /// </summary>
    /// <param name="isEquipping"></param>
    private void PutFlamethrowerEmitter_InPlace(bool isEquipping) {
        var projPos = CurrWeapon.transform.GetChild(2);
        if (isEquipping) {
            _isFlamethrowerEquipped = true;
            flamethrowerEmission.transform.SetParent(projPos);
            flamethrowerEmission.transform.localPosition = Vector3.zero;
            flamethrowerEmission.transform.localRotation = Quaternion.Euler(Vector3.zero);
            flamethrowerEmission.transform.localScale = new Vector3(.2f, .2f, .2f);
        }
        else {
            _isFlamethrowerEquipped = false;
            flamethrowerEmission.transform.localScale = new Vector3(1f, 1f, 1f);
            projPos.DetachChildren();
        }
    }

    /// <summary>
    /// ASSUMES that an object is in the environment with precisely the right name:
    /// 'dummy-' then the weapon name.
    /// </summary>
    private void TossAside_CurrWeapon() {
        if (currIndex == 0 || currIndex == 9)// Sarge always keeps m16a1, and obviously does not throw out a mine if he's out of mines.
            return;
        // make sure the discarded weapon moves in relation to Sarge, not the world space.
        GameObject tempObj = new GameObject("DirThatTheGunFlies");
        tempObj.transform.parent = gameObject.transform;
        tempObj.transform.localPosition = new Vector3(-3f, 3f, 3f);
        Vector3 dir = tempObj.transform.position - transform.position;
        //instantiate the discarded weapon's dummy copy. ASSUMES it is named a certain way.
        var obj = GameObject.Find($"dummy-{weaponScripts[currIndex].Name}");
        var dummyGun = Instantiate(obj, CurrWeapon.transform.position + dir/10f, CurrWeapon.transform.rotation);
        dummyGun.name = "Beth Lily"; // to help me find it when pausing Unity's play mode.
        dummyGun.GetComponent<Lifetime>().enabled = true;
        var body = dummyGun.GetComponent<Rigidbody>();
        body.AddTorque(Vector3.left, ForceMode.Impulse);
        body.AddForce(dir, ForceMode.Impulse);
        Destroy(tempObj);
        // fix a bug with audio continuing to play if the machine-gun or the flamethrower were firing
        if (string.Compare(CurrWeapon.name, "machine-gun", System.StringComparison.OrdinalIgnoreCase) == 0 ||
            string.Compare(CurrWeapon.name, "flamethrower", System.StringComparison.OrdinalIgnoreCase) == 0) {
            foreach (var source in audioLooper.GetComponents<AudioSource>()) {
                source.Stop();
            }
        }
    }

    private void Create_WeaponFireSound() {
        if (string.Compare(weaponScripts[currIndex].Name, "machine-gun", System.StringComparison.OrdinalIgnoreCase) == 0)
            return;// this weapon has a continuous sound and not a one-shot. It's handled in Update().
        GameObject obj = new GameObject("shotSound");
        obj.transform.parent = gameObject.transform;
        obj.transform.localPosition = Vector3.zero;
        var source = obj.AddComponent<AudioSource>();
        var clip = weaponScripts[currIndex].FireClip;
        source.clip = clip;
        source.PlayOneShot(clip);
        Destroy(obj, clip.length);
    }

    private void TossOut_MortLauncher_FromAnimEvent() {
        if (inventory.Check_AmmoQuantity_RemoveIfOut("mort-launcher") <= 0) {
            TossAside_CurrWeapon();
            // for unknown reason, this doesn't work when I simply call CycleWeapon(). The left-hand IK
            // will get set incorrectly if I do that.
            _input.cycleWeaponDir = new Vector2(0f, 1f);
        }
    }

    private void MineLayingCheck() {
        if (_controller.IsPlantingExpl) {
            if (!isExplPlantingProgressBarActive) {
                GlobalControl.SetActive_MineProgressBar(isActivating: true);
                GlobalControl.AdjustMineProgressBar(0.0f);
                isExplPlantingProgressBarActive = true;
            }
            AnimatorStateInfo animStateInfo = _anim.GetCurrentAnimatorStateInfo(0);
            if (animStateInfo.IsName("DepositMine")) {
                var nTime = animStateInfo.normalizedTime;
                GlobalControl.AdjustMineProgressBar(nTime);
            }
        }
    }

    /// <summary>
    /// ASSUMES the mine_example's name to be "Mine_Example".
    /// </summary>
    private void PlantExpl() {
        var pos = PlaceToLayExpl;
        float verticalDistance = explosiveObjToPlant.name == "Mine_Example" ? minMineDropDistance : 0f;
        var expl = Instantiate(explosiveObjToPlant, pos + Vector3.up*verticalDistance, explosiveObjToPlant.transform.rotation);
        expl.TryGetComponent_LogErrorOtherwise<AudioSource>(out AudioSource a, $"{explosiveObjToPlant.name}: I need an AudioSource component!");
        a.enabled = true;// it should start out as disabled so we don't hear it when the level loads up.
        if (expl.TryGetComponent<TNT>(out TNT tnt)) {
            tnt.StartExplode();// TNT is supposed to be on a countdown as soon as it spawns.
        }
        var physics = expl.AddComponent<Rigidbody>();// so it falls in case the player wants to drop one off of a height.
        string explName = explosiveObjToPlant.name == "Mine_Example" ? "mines" : "tnt";
        var amt = inventory.UpdateInventory(explName, -1);
        Update_AmmoDisplay(amt);
    }

    private Vector3 Get_Pos_OfExplPlacement() {
        var shootFrom = transform.position + Vector3.up * 10f + transform.forward * forwardMinePlacementDistance;
        Debug.DrawRay(shootFrom, Vector3.down * maxMineDropDistance, Color.black, 5f);
        Ray r = new Ray(shootFrom, Vector3.down);
        RaycastHit hit;
        Physics.Raycast(r, out hit, 15f, ((1 << LayerMask.NameToLayer("Default")) | (1 << LayerMask.NameToLayer("Ground/Opaque"))));
        Debug.Log($"{gameObject.name}: The raycast hit: {hit.collider.gameObject.name}");
        PlaceToLayExpl = hit.point;
        return hit.point;
    }

    /// <summary>
    /// Places a 3D reticule where the mine is going to be when Sarge is done laying it. The variable, 'PlaceToLayMine' needs to be known by this point.
    /// </summary>
    /// <param name="animationEvent"></param>
    private void ToggleExplIndicator(bool isTurningOn) {
        Debug.Log($"{gameObject.name}: explIndicator is {(explIndicator == null ? "" : "non-")}null");
        if (!isTurningOn && explIndicator != null) {  // we're removing the indicator
            Destroy(explIndicator);
            return;
        }
        else if (isTurningOn && explIndicator == null) {
            explIndicator = Instantiate(grenAim.grenAimReticule, PlaceToLayExpl + Vector3.up * .05f, grenAim.grenAimReticule.transform.rotation);
            // to prevent intersection with the ground texture, I move the mine up slightly.
            explIndicator.SetActive(true);
            explIndicator.transform.localScale *= .5f;
        }
    }

    /// <summary>
    /// Here is where Players regain control of Sarge now that he's done planting the mine. By setting a flag in the ThirdPersonController, and then the controller
    /// returns control of Sarge to the Player.
    /// </summary>
    /// <param name="animationEvent"></param>
    private void Done_With_PlantingExpl_Anim(AnimationEvent animationEvent) {
        _input.fire = false; // The InputActionAsset was disabled earlier, which means its setting of 'true' will persist to this point.
        _controller.SetActive_SpecifiedPlayerActions(isSettingActive: true,
            "Move", "Look", "Jump", "Sprint", "Crouch", "Prone", "Action", "Grenade", "CycleWeapon", "Fire", "FireRelease", "Aim");
        _anim.SetBool(_animIDDepositMine, false);
        _controller.IsPlantingExpl = false;
        _controller.SetPlayerEncumbered("", false);
        frameCount = -1;
        LerpAimLayerWeight(0f);
        GlobalControl.SetActive_MineProgressBar(isActivating: false);
        isExplPlantingProgressBarActive = false;
        PlantExpl();
        ToggleExplIndicator(isTurningOn: false);
    }

    public void OnDestroy() {
        if (weaponObjects != null)
            weaponObjects.Clear();
        if (weaponScripts != null)
            weaponScripts.Clear();
        if (pickupAmts != null)
            pickupAmts.Clear();
    }
}
