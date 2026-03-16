using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ShutDownZappers : MonoBehaviour
{
    [SerializeField] private GlobalControl _gc;
    [SerializeField] private LevelController lvlCtl;
    private IStartDialogue dialogueStarter;
    [SerializeField] private Transform targetRot;
    [SerializeField] private float timeForRotation;

    [SerializeField] private string messageToPlayer;

    private void OnTriggerEnter(Collider other) {
        if (other.gameObject.name.ToLower() == "sarge") {

            // no clue why casting doesn't work here
            // ((IStartDialogue) lvlCtl).Run_FlashDialogue_Sequence(messageToPlayer, 5f, FactionHelper.Global_PlayerFactionSelection);

            lvlCtl.Run_FlashDialogue_Sequence(messageToPlayer, 5f, FactionHelper.Global_PlayerFactionSelection);
            lvlCtl.DisableTheZappers();
            gameObject.TryGetComponent_HardCodedErrorMsg<Collider>(out Collider c);
            gameObject.TryGetComponent_HardCodedErrorMsg<AudioSource>(out AudioSource a);
            a.Play();
            c.enabled = false;
            StartCoroutine(transform.Slerp_Transform(targetRot, timeForRotation));
        }
    }
}