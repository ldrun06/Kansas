using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;

[CustomEditor(typeof(Bug_Controller))]
public class Ant_ControllerEditor : Editor {
    private void OnSceneGUI() {
        Bug_Controller ant_controller = (Bug_Controller)target;
        Handles.color = Color.green;
        var pos = ant_controller.transform.position;
        Handles.DrawWireArc(pos, Vector3.up, Vector3.forward, 360.0f, ant_controller.viewRadius);
        Handles.color = Color.red;
        var eyes = pos + Vector3.up * ant_controller.verticalAimOffset;
        var attackRangeEnd = eyes + ant_controller.transform.forward * ant_controller.attackRange;
        Handles.DrawLine(eyes, attackRangeEnd);
    }
}
