using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.AI;

public class RotateOnRamps : MonoBehaviour
{
    [SerializeField] private Vector3[] points;
    //public float MinAngle;
    //private NavMeshAgent _nma;
    private RaycastHit hit;
    private void Start() {
        points = new[] {
            transform.position,
            transform.position,
            transform.position
        };
        StartCoroutine(KeepTrackOfThreePoints());
        //gameObject.TryGetComponent_LogErrorOtherwise<NavMeshAgent>(out _nma, $"{gameObject.name}: I need a NavMeshAgent!");
    }

    private void Update() {
        FaceTarget();
    }
    void FaceTarget() {
        if (Physics.Raycast(transform.position, -transform.up, out hit, 3f, (1 << 6))) {
            var newUp = hit.normal;
            Vector3 newestAndMiddle = new Vector3(points[2].x - points[1].x, points[2].y - points[1].y, points[2].z - points[1].z);
            transform.rotation = Quaternion.LookRotation(
                                    newestAndMiddle.normalized,
                                    newUp
            );
        }

        
    }

    //I'm keeping the unused code here, because it took a while to write and I'm proud of it and I'm mostly sure it would have fucking worked.
    // god damn navmeshagent was undoing the rotations even after I set its 'updateRotation' to false.
    private IEnumerator KeepTrackOfThreePoints() {
        //moving from A to B to C to D
        //a, a, b YRN
        //a, b, c YRN
        //b, c, d YRN
        //c, d, d
    while (true) {
            points[1] = points[2];
            points[2] = transform.position;
            //RotateIfNeeded();
            yield return null;
            points[0] = points[1];
        }
    }

    //private void ResetPoints() {
    //    points[0] = points[1] = points[2] = transform.position;
    //}

    //private void RotateIfNeeded() {
    //    float slope1 = (points[1].y - points[0].y) / (points[1].z - points[0].z);
    //    float slope2 = (points[2].y - points[0].y) / (points[2].z - points[0].z);

    //    Vector2 middleAndOldest = new Vector2(points[1].z - points[0].z, points[1].y - points[0].y);
    //    Vector2 newestAndOldest = new Vector2(points[2].z - points[0].z, points[2].y - points[0].y);


    //    float angle = Vector2.Angle(middleAndOldest, newestAndOldest);
    //    Debug.Log($"RotateOnRamps Diags: {gameObject.name}: Slope calculated: {angle}");
    //    if (angle > MinAngle) {
    //        Debug.Log($"RotateOnRamps Diags: Before rotation: up vector: {transform.up}\nfor vector: {transform.forward}");
    //        transform.Rotate(angle, 0f, 0f); //NMA somehow prevents this from working, even though I set updateRotation to false.
    //        var newUp = transform.up;
    //        var newForward = transform.forward;
    //        Debug.Log($"RotateOnRamps Diags: After rotation: up vector: {newUp}\nfor vector: {newForward}");

    //        //Vector2 newestAndMiddle = new Vector2(points[2].z - points[1].z, points[2].y - points[1].y);
    //        transform.rotation = Quaternion.LookRotation(newForward, newUp);
    //        ResetPoints();
    //    }
    //}
}
