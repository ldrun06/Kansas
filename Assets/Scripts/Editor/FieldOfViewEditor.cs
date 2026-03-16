using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;

[CustomEditor(typeof(FieldOfView))]
public class FieldOfViewEditor : Editor {
    private void OnSceneGUI() {
        FieldOfView fov = (FieldOfView)target;
        Handles.color = Color.white;
        var pos = fov.transform.position;
        Handles.DrawWireArc(pos, Vector3.up, Vector3.forward, 360.0f, fov.radius);
        Handles.color = Color.red;
        Handles.DrawWireArc(pos, Vector3.up, Vector3.forward, 360.0f, fov.aIViewDistance);

        Vector3 viewAngle01 = DirectionFromAngle(fov.transform.eulerAngles.y, -fov.angle / 2);
        Vector3 viewAngle02 = DirectionFromAngle(fov.transform.eulerAngles.y, fov.angle / 2);

        Handles.color = Color.yellow;
        Handles.DrawLine(pos, pos + viewAngle01 * fov.radius);
        Handles.DrawLine(pos, pos + viewAngle02 * fov.radius);

        Vector3 eyeStart = pos + Vector3.up * fov.verticalAimOffset;
        Handles.DrawLine(eyeStart, eyeStart + fov.transform.forward);

        if (fov.CanSeeEnemy) {
            Handles.color = Color.green;
            if (fov != null && fov.SightedTarget != null)
            Handles.DrawLine(pos, fov.SightedTarget.transform.position);
        }
    }
    private Vector3 DirectionFromAngle(float eulerY, float angleInDegrees) {
        angleInDegrees += eulerY;
        return new Vector3(Mathf.Sin(angleInDegrees * Mathf.Deg2Rad), 0, Mathf.Cos(angleInDegrees * Mathf.Deg2Rad));
    }
}
