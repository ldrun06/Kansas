using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CallTriggerFromAnimEvent : MonoBehaviour
{
    private int _animIDFallingBack;

    private void Start() {
        _animIDFallingBack = Animator.StringToHash("Lvl5_PushedOutWindow");
    }

    public void CallTrigger() {
        var haplessSoldier = GameObject.Find("HaplessSoldier");
        haplessSoldier.TryGetComponent_LogErrorOtherwise<Animator>(out Animator haplessSoldierAnim, $"{haplessSoldier.gameObject.name}: I need an Animator component!");
        haplessSoldierAnim.SetTrigger(_animIDFallingBack);
    }
}
