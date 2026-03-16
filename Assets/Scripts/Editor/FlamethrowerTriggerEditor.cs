using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using Unity.VisualScripting;

[CustomEditor(typeof(FlamethrowerTrigger))]
public class FlamethrowerTriggerEditor : Editor {
    private void OnSceneGUI() {
        FlamethrowerTrigger ft = (FlamethrowerTrigger)target;
        Handles.color = Color.yellow;
        var pos = ft.transform.position;
        Handles.DrawLine(pos, (pos + ft.flameReachDistance * ft.transform.forward));
        Handles.DrawLine(pos, (pos + (Vector3.up + Vector3.right) * ft.flameReachRadius));
    }
}
