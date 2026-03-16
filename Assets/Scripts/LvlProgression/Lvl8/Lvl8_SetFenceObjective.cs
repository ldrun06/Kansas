using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Lvl8_SetFenceObjective : MonoBehaviour
{
    [SerializeField] private Lvl8Ctl lvl8Ctl;

    private void OnTriggerEnter(Collider other) {
        if (other.gameObject.name.ToLower() == "sarge") {
            lvl8Ctl.SetFenceObjective();
            lvl8Ctl.Run_FlashDialogue_Sequence("Bridge crossed. Now disable electric fence.",
                5f, FactionHelper.Global_PlayerFactionSelection);
            GetComponent<Collider>().enabled = false;
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
