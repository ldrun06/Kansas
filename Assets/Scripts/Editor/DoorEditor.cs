using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(Door))]
public class DoorEditor : Editor {
    private void OnSceneGUI() {
        Door targ = (Door)target;

        Handles.color = Color.white;
        var pos = targ.transform.position;
        Handles.DrawWireArc(pos, Vector3.up, Vector3.forward, 360.0f, targ.minDistanceSargeOpensDoorAt);
    }
}
