using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class Lvl8_PrisonerSpiderOMaticAnimSpeedCntrllr : MonoBehaviour
{
    private int _animIDMotionSpeed;
    [SerializeField] private float currentVel;
    private NavMeshAgent _nma;
    private Animator _anim;
    void Awake()
    {
        _animIDMotionSpeed = Animator.StringToHash("MotionSpeed");
        gameObject.TryGetComponent_LogErrorOtherwise<NavMeshAgent>(out _nma, $"{gameObject.name}: I need a NavMeshAgent!");
        gameObject.TryGetComponent_LogErrorOtherwise<Animator>(out _anim, $"{gameObject.name}: I need an Animator component!");
    }

    // Update is called once per frame
    void Update()
    {
        if (_nma.enabled) {
            currentVel = _nma.velocity.magnitude;
            _anim.SetFloat(_animIDMotionSpeed, currentVel * 6);
        }
    }
}
