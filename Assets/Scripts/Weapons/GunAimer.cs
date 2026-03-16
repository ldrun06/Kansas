using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GunAimer : MonoBehaviour
{
    private FieldOfView fov;
    // Start is called before the first frame update
    void Start()
    {
        if (!TryGetComponent<FieldOfView>(out fov))
            Debug.LogError($"{gameObject.name}: I need a FieldOfView component!");
    }

    public Vector3 GetDir(Vector3 firingSpot) {
        if (fov.SightedTarget != null) {
            Vector3 aimingSpot = (fov.SightedTarget.transform.position + Vector3.up * fov.verticalAimOffset);
            if (fov.SightedTarget.TryGetComponent<Collider>(out Collider c))
                aimingSpot = c.Give_VerticalCentre_OfColliderer();
            else
                Debug.LogError($"{fov.SightedTarget.name} should have a collider if he's being aimed at!");
            return (aimingSpot - firingSpot).normalized;
        }
        return transform.forward;
    }
}
