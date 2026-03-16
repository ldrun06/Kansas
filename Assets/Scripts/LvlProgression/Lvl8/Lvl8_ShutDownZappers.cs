using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Lvl8_ShutDownZappers : MonoBehaviour
{
    [SerializeField] private GlobalControl _gc;
    [SerializeField] private Lvl8Ctl lvl8Ctl;
    [SerializeField] private Transform targetRot;
    [SerializeField] private float timeForRotation;
    private void OnTriggerEnter(Collider other) {
        if (other.gameObject.name.ToLower() == "sarge") {
            lvl8Ctl.DisableTheZappers();
            lvl8Ctl.SetShrapObjective();
            lvl8Ctl.Run_FlashDialogue_Sequence($"Electric fence disabled.<br>Now enter the base and rescue <color={_gc.playerHtml}>Shrap</color>.",
                5f, FactionHelper.Global_PlayerFactionSelection);
            gameObject.TryGetComponent_LogErrorOtherwise<Collider>(out Collider c, $"{gameObject.name}: How could this have even been triggered " +
                $"without a collider?!");
            gameObject.TryGetComponent_LogErrorOtherwise<AudioSource>(out AudioSource a, $"{gameObject.name}: I need an AudioSource component!");
            a.Play();
            c.enabled = false;
            StartCoroutine(transform.Slerp_Transform(targetRot, timeForRotation));
        }
    }
}