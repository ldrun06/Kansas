using UnityEngine;
using UnityEditor;

[CustomEditor(typeof(LandMine))]
public class LandMineEditor : Editor {
    private void OnSceneGUI() {
        LandMine expl = (LandMine)target;
        Handles.color = Color.yellow;
        var pos = expl.transform.position;
        Handles.DrawWireArc(pos, Vector3.up, Vector3.forward, 360f, expl.radius);
        Handles.color = Color.white;
        Handles.DrawWireArc(pos, Vector3.up, Vector3.forward, 360f, expl.cameraShakeRadius);
    }
}
