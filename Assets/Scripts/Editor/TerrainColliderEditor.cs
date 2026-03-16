using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(TerrainCollider))]
public class TerrainColliderEditor : Editor
{
    private static bool AddMode;
    private void OnSceneGUI() {
        TerrainCollider t = (TerrainCollider)target;
        Event e = Event.current;
        if (e.keyCode == KeyCode.A && e.type == EventType.KeyUp) {
            AddMode = !AddMode;
            Debug.Log($"TerrainColliderEditor script: 'A' key was pressed. New AddMode: {AddMode}");
        }
        if (e.type == EventType.MouseDown) {
            //Debug.Log($"TerrainEditor script: MouseDown detected. Now checking AddMode, which is currently {AddMode}");
            if (AddMode) {
                //Debug.Log($"TerrainEditor script: AddMode is {AddMode}. So we're trying to do a raycast.");
                Ray worldRay = HandleUtility.GUIPointToWorldRay(Event.current.mousePosition);
                RaycastHit hitInfo;
                if (Physics.Raycast(worldRay, out hitInfo)) {
                    Debug.Log($"TerrainEditor script: Raycast hit for creating your object. Layer it hit: {LayerMask.LayerToName(hitInfo.collider.gameObject.layer)}.\n" + 
                        $"Object it hit: {hitInfo.collider.gameObject.name}");
                    //Debug.Log($"TerrainEditor script: Raycast successful. New object being made.");
                    //var newObj = GameObject.Instantiate(new GameObject(GUID.Generate().ToString()));
                    var newObj = new GameObject("Beth Lily " + GUID.Generate().ToString());
                    newObj.transform.position = hitInfo.point;
                }
            }
        }
    }

}
