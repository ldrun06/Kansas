using UnityEngine;
using UnityEditor;

[CanEditMultipleObjects]
[CustomEditor(typeof(Combustible))]
public class CombustibleEditor : Editor {
    private void OnSceneGUI() {
        Combustible expl = (Combustible)target;
        Handles.color = Color.yellow;
        var pos = expl.transform.position;
        Handles.DrawWireArc(pos, Vector3.up, Vector3.forward, 360f, expl.radius);
        Handles.color = Color.white;
        Handles.DrawWireArc(pos, Vector3.up, Vector3.forward, 360f, expl.cameraShakeRadius);
    }
}
