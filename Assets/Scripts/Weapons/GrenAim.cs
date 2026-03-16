using StarterAssets;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GrenAim : MonoBehaviour {
    private StarterAssetsInputs _input;
    private GameObject _mainCamera;
    private float _rotationVelocity;
    private Vector3 _whereGrenWillEndUp;
    private Inventory _inventory;
    private ThirdPersonController _controller;
    private Queue<GameObject> grensQueue;
    private float _aimingCeilingDistance;
    //private GameObject grenadeBeingAimed;

    [SerializeField] private Grenade grenadeScript;
    [SerializeField] private Projection _projection;
    [SerializeField] private float grenThrowForce;
    [SerializeField] private float GrenAimSensitivity;
    [Tooltip("The CameraFollowRoot stays at this x-rotation while aiming a grenade or mortar.")]
    [SerializeField] public float StaticCameraXRotation;
    [SerializeField] private Transform cameraFollowRoot;
    [SerializeField] private float cameraUpwardsShiftDistanceStanding;
    [SerializeField] private float cameraUpwardsShiftDistanceCrouching;
    [SerializeField] private float cameraUpwardsShiftDistanceProne;
    [SerializeField] private float cameraSidewaysShiftDistance;
    [SerializeField] private Transform grenSpawnTransform;
    [SerializeField] private float maxStartHeightForDownwardRaycast;
    [SerializeField] private float maxDistanceForDownwardRaycast;
    [SerializeField] private float startDistanceFromSarge;
    [SerializeField] private GameObject grenadeObject;
    [SerializeField] private LayerMask grenAimMask;
    [SerializeField] private Transform launchDirTransform;
    [SerializeField] private Vector3 _whereToPutReticule;
    [SerializeField] private float maxMortarDistance;
    [SerializeField] private GlobalControl _globalControl;

    public GameObject grenAimReticule;
    public GameObject smokingProjectile;
    public float _grenAim_UpDown;
    public Vector3 WhereMortarFallsFrom;
    public bool AimMode;

    private void Awake() {
        // get a reference to our main camera
        if (_mainCamera == null) {
            _mainCamera = GameObject.FindGameObjectWithTag("MainCamera");
        }

        grenadeObject.TryGetComponent_LogErrorOtherwise<Renderer>(out Renderer r, $"{gameObject.name}: my example grenade object needs a Renderer component!");
        r.material = _globalControl.FactionMaterials.MaterialsList[FactionHelper.Global_PlayerFactionSelection];
    }

    void Start() {
        if (_mainCamera == null) {
            _mainCamera = GameObject.FindGameObjectWithTag("MainCamera");
        }
        WhereMortarFallsFrom = Vector3.zero;
        _input = GetComponent<StarterAssetsInputs>();
        grenAimReticule.SetActive(false);
        _controller = GetComponent<ThirdPersonController>();
        _inventory = GetComponent<Inventory>();
        grensQueue = new();
    }

    // Update is called once per frame
    void Update() {
        //Debug.Log($"GrenAim Diags:grensQueue.Count: ${grensQueue.Count}\n" +
        //    $" _controller.aimSettings.isAimingGrenade: {_controller.aimSettings.isAimingGrenade}");
        if (grensQueue.Count > 0 && _controller.aimSettings.isAimingGrenade) {
            var grenBeingAimed = grensQueue.Peek();
            Debug.Log($"GrenAim Diags: _controller.aimSettings.isAimingGrenade: {_controller.aimSettings.isAimingGrenade}");
            _projection.Update_ObjectPositions();
            grenBeingAimed.transform.localPosition = Vector3.zero;// it drifts for some reason so it has to be continuously reset.
            AimUp_OrDown();
            //after the physics simulation, we get the last known position of the object that was thrown
            if (_projection.Are_PhysicsScenes_Valid())
                _whereGrenWillEndUp = _projection.SimulateTrajectory(grenadeScript, launchDirTransform.transform.position, launchDirTransform.forward * grenThrowForce);
        }
    }

    private void DropMortarRoundFromSky() { // called via an "Invoke" method in Weapons.cs so I can have a delay
        if (WhereMortarFallsFrom == Vector3.zero)
            return;
        var fallingMortar = Instantiate(smokingProjectile,
            WhereMortarFallsFrom,
            smokingProjectile.transform.rotation);
        // fallingMortar.TryGetComponent_LogErrorOtherwise<Explosive>(out Explosive e, $"{gameObject.name}: my smoking projectile could not find its 'Explosive' component script!");
        fallingMortar.transform.Rotate(new Vector3(0f, 0f, 180f), Space.Self);
        fallingMortar.GetComponent<AudioSource>().enabled = false;
        var rb = fallingMortar.GetComponent<Rigidbody>();
        rb.useGravity = true;
        WhereMortarFallsFrom = Vector3.zero;
    }

    /// <summary>
    /// The animated reticule's location is overridden if Sarge is using a grenade.
    /// Wasteful, I know, but I didn't want to erase the old functionality.
    /// </summary>
    /// <param name="isUsingMortar"></param>
    public void MoveReticuleThisFrame() {
        _aimingCeilingDistance = GetCeilingHeight();
        FindWhereTheReticuleGoes();
        PlaceReticuleInFrontOfSarge();
        grenAimReticule.SetActive(true);
        if (_input.look != Vector2.zero) {
            RotateSarge();
            var diff = Mathf.Clamp(-1 * _input.look.y, -0.5f, 0.5f);
            // Debug.Log($"{gameObject.name}: y-input clamped and is now: {diff}");
            if (IsWithinLaunchingDistance(diff))
                startDistanceFromSarge += diff;
        }
    }

    /// <summary>
    /// Checks if there is a ceiling above Sarge.
    /// </summary>
    /// <returns>The height from which the downward raycast will be casted.</returns>
    private float GetCeilingHeight() {
        RaycastHit hit;
        var pos = transform.position;
        if (!Physics.Raycast(pos, Vector3.up, out hit, maxDistance: maxStartHeightForDownwardRaycast, LayerMask.GetMask("Ground/Opaque"))) {
            return maxStartHeightForDownwardRaycast;// maximum height
        }
        return hit.point.y - pos.y;
    }

    private void FindWhereTheReticuleGoes() {
        if (_controller.aimSettings.isAimingGrenade) {
            _whereToPutReticule = _whereGrenWillEndUp + Vector3.up * .1f;
        }
        else { // mortar launching
            var downwardRaycastStartPos = transform.position + transform.forward * startDistanceFromSarge
                + Vector3.up * _aimingCeilingDistance;
            var ray = new Ray(downwardRaycastStartPos, Vector3.down);
            RaycastHit hit;
            if (Physics.Raycast(downwardRaycastStartPos, Vector3.down, out hit, maxDistance: maxDistanceForDownwardRaycast, grenAimMask)) {
                //Debug.Log("GrenAim Diags: Changing where to put reticle for mortar aiming.");
                _whereToPutReticule = hit.point + Vector3.up * 0.1f;// shift up so it doesn't merge with ground.
            }
            else {
                //Debug.LogError("GrenAim Diags: the downward raycast should always hit something.");
            }
                Debug.DrawLine(downwardRaycastStartPos, _whereToPutReticule, Color.yellow, duration: 3f);
        }
    }

    private bool IsWithinLaunchingDistance(float diff) {
        var check = startDistanceFromSarge + diff;
        if (check > 1.0f)
            if (check < maxMortarDistance)
                return true;
        return false;
    }

    private void PlaceReticuleInFrontOfSarge() {
        var rot = grenAimReticule.transform.rotation;
        grenAimReticule.transform.SetPositionAndRotation(_whereToPutReticule, rot);
    }

    public void ShutOffReticule() {
        startDistanceFromSarge = 10.0f;
        grenAimReticule.SetActive(false);
    }

    public void RotateSarge(bool includeY = true) {
        Vector3 inputDirection = new Vector3(_input.move.x, 0.0f, includeY ?
            _input.move.y :
            0f)
            .normalized;
        var target = Mathf.Atan2(inputDirection.x, inputDirection.z) * Mathf.Rad2Deg +
                                    _mainCamera.transform.eulerAngles.y;
        float rotation = Mathf.SmoothDampAngle(transform.eulerAngles.y, target, ref _rotationVelocity,
            0.01f);
        // The short smooth time is because it makes Sarge's grenade aiming look more like in the original.

        // rotate to face input direction relative to camera position
        transform.rotation = Quaternion.Euler(0.0f, rotation, 0.0f);
    }

    public void SpawnDummyGrenade() {
        var grenBeingAimed = Instantiate(grenadeObject, grenSpawnTransform.transform.position, Quaternion.identity);
        grensQueue.Enqueue(grenBeingAimed);
        grenBeingAimed.GetComponent<Rigidbody>().useGravity = false;
        grenBeingAimed.GetComponent<Rigidbody>().freezeRotation = true;
        grenBeingAimed.transform.parent = grenSpawnTransform;
    }

    public void LaunchGren() {
        var grenBeingLaunched = grensQueue.Dequeue();
        grenBeingLaunched.transform.parent = null;
        grenBeingLaunched.GetComponent<Rigidbody>().useGravity = true;
        grenBeingLaunched.transform.position = _projection.Last_SimulatedLaunchSpot;
        grenBeingLaunched.GetComponent<Grenade>().Launch(launchDirTransform.forward * grenThrowForce, false);
        grenBeingLaunched.GetComponent<Grenade>().StartExplode();
    }

    public void DestroyDummyGrenade() {
        if (grensQueue.Count > 0) {
            var grenDummy = grensQueue.Dequeue();
            Destroy(grenDummy, 0f); // now it's null.
        }
    }

    /// <summary>
    /// Starts the visual display that shows the player where the grenade will fly to.
    /// </summary>
    public void StartPhysicsScene() {
        _projection.Create_PhysicsScene();
        _grenAim_UpDown = -30f; // set the initial gren throw aim angle
        grenAimReticule.SetActive(true);
        //grenTrajectory_Coroutine = StartCoroutine(PhysicsSim_Coroutine());
        // so Sarge doesn't block the view when we're aiming the gren
        PlaceCameraForAimingExplosives(isSettingToAim: true);
    }

    public void PlaceCameraForAimingExplosives(bool isSettingToAim) {
        float upwardDistance = _controller.isCrouched ? cameraUpwardsShiftDistanceCrouching :
            _controller.isProne ? cameraUpwardsShiftDistanceProne :
            cameraUpwardsShiftDistanceStanding;
        if (isSettingToAim && !AimMode) {
            AimMode = true;
            _controller.ToggleCamera_ClampRestrictions(isNormal: false, StaticCameraXRotation, StaticCameraXRotation);
            //Debug.Log($"GrenAim Diags: moving camera up by {cameraUpwardsShiftDistance}\n" +
            //    $"and right by {cameraSidewaysShiftDistance}");
            cameraFollowRoot.transform.localPosition += Vector3.up * upwardDistance;
            cameraFollowRoot.transform.localPosition += Vector3.right * cameraSidewaysShiftDistance;
        }
        else if (!isSettingToAim && AimMode){
            AimMode = false;
            _controller.ToggleCamera_ClampRestrictions(isNormal: true);
            //Debug.Log($"GrenAim Diags: moving camera back down by {cameraUpwardsShiftDistance}\n" +
            //    $"and back left by {cameraSidewaysShiftDistance}");
            cameraFollowRoot.transform.localPosition += Vector3.down * upwardDistance;
            cameraFollowRoot.transform.localPosition += Vector3.left * cameraSidewaysShiftDistance;
        }
    }

    private void DecrementGrenInventory() {
        _globalControl.GrenCnt.text = $"{_inventory.UpdateInventory("gren", -1)}";
    }

    /// <summary>
    /// Ends the visual display that shows the player where the grenade will fly to.
    /// </summary>
    public void EndPhysicsScene() {
        //StopCoroutine(grenTrajectory_Coroutine);
        launchDirTransform.localRotation = Quaternion.Euler(Vector3.zero);
        _projection.Cancel_PhysicsScene();
        grenAimReticule.SetActive(false);
        DecrementGrenInventory();
        PlaceCameraForAimingExplosives(isSettingToAim: false);
    }

    private IEnumerator PhysicsSim_Coroutine() {
        WaitForSeconds wait = new WaitForSeconds(.1f);
        while (true) {
            yield return wait;
            //Debug.Log("Doing stuff in the coroutine...");
            _projection.Update_ObjectPositions();
            var grenadeBeingAimed = grensQueue.Peek();
            grenadeBeingAimed.transform.localPosition = Vector3.zero;// it drifts for some reason so it has to be continuously reset.
            AimUp_OrDown();
            //after the physics simulation, we get the last known position of the object that was thrown
            _whereGrenWillEndUp = _projection.
                SimulateTrajectory(grenadeScript, launchDirTransform.transform.position, launchDirTransform.forward * grenThrowForce);
        }
    }

    private void AimUp_OrDown() {
        var diff = GrenAimSensitivity * _input.look.y * Time.deltaTime;
        _grenAim_UpDown += diff;
        //Debug.Log(string.Format("Diff: {0}\ninput.y: {1}", diff, _input.look.y));
        _grenAim_UpDown = Mathf.Clamp(_grenAim_UpDown, -80, 80f);
        launchDirTransform.localRotation = Quaternion.Euler(_grenAim_UpDown, 0f, 0f);
    }

    //private void OnDrawGizmos() {
    //    //Gizmos.DrawSphere(_whereToPutReticule, 2f);
    //}
}
