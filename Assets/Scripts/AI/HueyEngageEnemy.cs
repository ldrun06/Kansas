using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HueyEngageEnemy : EngageEnemy
{
    public override void Fight_UpdateFrame(GameObject enemyRef) {
        //Debug.Log("HueyEngageEnemy Diags: Fight_UpdateFrame has been called.");
        _targetRef = enemyRef;
        if (_aimAtObj == null) {
            Init_AimAtObj();
        }
        OffsetAim();
        _aimDir = -1 * (projectilePos.position - _aimAtObj.transform.position + _aimOffset);
        if (++frameCount % FiringInterval == 0) {
            frameCount = 0;
            FireAShot();
            Spawn_ShellCasing();
            if (isMchnGn_Firing == false) {
                SetActive_MGun(isStartingFire: true);
            }
        }
    }

    // Start is called before the first frame update
    void Start() {
        Initialize_Fields();
    }

    // Update is called once per frame
    void Update()
    {
        if (isMchnGn_Firing && !Engaged) {
            SetActive_MGun(isStartingFire: false);
            _targetRef = null;
            Destroy(_aimAtObj);
            _aimAtObj = null;
        }
    }

    public void ShutOffMachineGun() {
        SetActive_MGun(isStartingFire: false);
    }
}