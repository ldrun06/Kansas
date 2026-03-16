using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(FollowSarge))]
public class FollowSargeEditor : Editor {
    private void OnSceneGUI() {
        FollowSarge fs = (FollowSarge)target;

        Handles.color = Color.white;
        var pos = fs.transform.position;
        Handles.DrawWireArc(pos, Vector3.up, Vector3.forward, 360.0f, fs.FollowViewRadius);
    }
}
