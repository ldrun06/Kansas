using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using System.Linq;
using StarterAssets;
using System;

/// <summary>
/// Original unmodified class written by Matthew J. Spencer.
/// </summary>
public class Projection : MonoBehaviour {
    [SerializeField] private LineRenderer _line;
    [SerializeField] private GameObject Reticule;
    [SerializeField] private int _maxPhysicsFrameIterations = 100;
    [SerializeField] private float _physicsTimeStepSize = .01f;
    [Tooltip("The parents in the hierarchy of each collider that takes part in the grenade launch physics simulation.")]
    [SerializeField] private List<Transform>_grenSimCollidersParents;
    [SerializeField] private GlobalControl _globalControl;
    [SerializeField] private List<Material> glowyMaterials;

    public Scene SimulationScene;
    public PhysicsScene PhysicsScene;
    private readonly Dictionary<Transform, Transform> _spawnedObjects = new Dictionary<Transform, Transform>();

    public Vector3 Last_SimulatedLaunchSpot;

    private void Start() {
        SetGlowyMaterials();
    }

    public bool Are_PhysicsScenes_Valid() {
        return SimulationScene.IsValid() && PhysicsScene.IsValid();
    }

    private void MoveGameObjectToPhysicsScene(GameObject obj) {
        Transform t = obj.transform;
        var ghostObj = Instantiate(t.gameObject, t.position, t.rotation);
        if (ghostObj.TryGetComponent<Renderer>(out Renderer ren))
            ren.enabled = false;
        if (SimulationScene != null)
            SceneManager.MoveGameObjectToScene(ghostObj, SimulationScene);
        if (!ghostObj.isStatic) _spawnedObjects.TryAdd(t, ghostObj.transform);
    }

    public void Create_PhysicsScene() { // called on grenade aim.
        SimulationScene = SceneManager.CreateScene($"GrenThrowSim_{Guid.NewGuid()}", new CreateSceneParameters(LocalPhysicsMode.Physics3D));
        PhysicsScene = SimulationScene.GetPhysicsScene();
        _line.gameObject.SetActive(true);
        foreach (Transform parent in _grenSimCollidersParents) {
            foreach (Transform childe in parent) {
                MoveGameObjectToPhysicsScene(childe.gameObject);
            }
        }
    }

    public void Update_ObjectPositions() {
        foreach (var item in _spawnedObjects) {
            item.Value.position = item.Key.position;
            item.Value.rotation = item.Key.rotation;
        }
    }

    /// <summary>
    /// Calculates where a grenade would go _maxPhysicsFrameIterations into the future. Shows line in
    /// 3D space that follows the gren's path. Saves the initial launch position in a variable.
    /// </summary>
    /// <param name="gren">The object with a Grenade script attached.</param>
    /// <param name="pos">The launch point.</param>
    /// <param name="velocity">The launch direction.</param>
    /// <returns>The point in 3D world space where the gren ends up after
    /// _maxPhysicsFrameIterations.</returns>
    public Vector3 SimulateTrajectory(Grenade gren, Vector3 pos, Vector3 velocity) {
        Last_SimulatedLaunchSpot = pos;
        var ghostObj = Instantiate(gren.gameObject, pos, Quaternion.identity);
        Debug.DrawRay(pos, Vector3.up, Color.blue, 1f);
        ghostObj.TryGetComponent_HardCodedErrorMsg<Grenade>(out Grenade grenScript);
        if (SimulationScene.IsValid())
            SceneManager.MoveGameObjectToScene(grenScript.gameObject, SimulationScene);
        grenScript.Launch(velocity, true);

        _line.positionCount = _maxPhysicsFrameIterations;

        for (var i = 0; i < _maxPhysicsFrameIterations; i++) {
            PhysicsScene.Simulate(_physicsTimeStepSize);
            _line.SetPosition(i, grenScript.transform.position);
            //if (grenScript.IsGrounded) Debug.Log("Projection Diags: gren is grounded.");
            // The object's scripts are not run during the sim, so nothing can set 'isgrounded'.
        }

        var ret = ghostObj.transform.position;
        Destroy(ghostObj.gameObject);
        return ret;
    }

    public void Cancel_PhysicsScene() {
        SceneManager.UnloadSceneAsync(SimulationScene, UnloadSceneOptions.None);
        _spawnedObjects.Clear();
        _line.gameObject.SetActive(false);
    }

    private void SetGlowyMaterials() {
        Material matGlowy = glowyMaterials[_globalControl.FactionMaterials.PlayerFactionSelection];
        _line.material = matGlowy;
        Reticule.GetComponent<Renderer>().material = matGlowy;
        Renderer r;
        foreach (Transform t in Reticule.transform) {
            if (t.gameObject.TryGetComponent<Renderer>(out r)) {
                r.material = matGlowy;
            }
        }
    }
}