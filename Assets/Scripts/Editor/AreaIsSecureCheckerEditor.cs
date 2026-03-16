using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(AreaIsSecureChecker))]
public class AreaIsSecureCheckerEditor : Editor
{
    private void OnSceneGUI() {
        AreaIsSecureChecker areaToShow = (AreaIsSecureChecker)target;
        Handles.color = Color.cyan;
        var pos = areaToShow.CentreOfArea.position;
        Handles.DrawWireArc(pos, Vector3.up, Vector3.forward, 360f, areaToShow.Radius);
        Handles.DrawWireArc(pos, Vector3.forward, Vector3.right, 360f, areaToShow.Radius);
        Handles.DrawWireArc(pos, Vector3.right, Vector3.forward, 360f, areaToShow.Radius);
    }
}
