using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TankEngageEnemy : EngageEnemy
{
    public Transform turret;
    public float rotationSpeed;
    private bool isTurretCentered;
    private Quaternion origRotTurret;
    // Start is called before the first frame update
    void Start()
    {
        origRotTurret = turret.transform.localRotation;
        Initialize_Fields();
    }

    // Update is called once per frame
    void Update()
    {
        if (!Engaged && !isTurretCentered)
            Recenter_Turret_OneFrame();
    }

    public override void Fight_UpdateFrame(GameObject enemyRef) {
        _targetRef = enemyRef;
        // face turret toward target
        FaceTowardEnemy(enemyRef);
        if (_aimAtObj == null) {
            Init_AimAtObj();
        }
        OffsetAim();
        _aimDir = -1 * (projectilePos.position - _aimAtObj.transform.position + _aimOffset);
        if (++frameCount % FiringInterval == 0) {
            frameCount = 0;
            FireAShot();
            Spawn_ShellCasing();
        }
    }

    public void Recenter_Turret_OneFrame() {
        turret.rotation = Quaternion.Slerp(turret.rotation, transform.rotation, Time.time * rotationSpeed* .05f);
        isTurretCentered = (turret.rotation == transform.rotation);
        //Debug.Log($"{gameObject.name}: recentering turret.");
    }

    public override void FaceTowardEnemy(GameObject enemyRef) {
        Vector3 relativePos = enemyRef.transform.position - transform.position;
        Quaternion rotation = Quaternion.LookRotation(relativePos, Vector3.up);
        turret.rotation = Quaternion.Slerp(transform.rotation, rotation, Time.time * rotationSpeed);
        //Debug.Log($"{gameObject.name}: facing turret toward enemy.");
        isTurretCentered = (turret.rotation == transform.rotation);
    }
}
