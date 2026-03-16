using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Lvl8_ReadyForNextPris : MonoBehaviour
{
    [SerializeField] private Lvl8Ctl lvl8Ctl;

    private void OnTriggerEnter(Collider other) {
        Debug.Log($"Lvl8_ReadyForNextPris Diags: trigger entered by {other.gameObject.name}");
        if (other.gameObject.name.StartsWith("Spider")) {
            //lvl8Ctl.DestroyDoomedPrisoner();
            lvl8Ctl.SendPrisoner_ToHisDeath();
            lvl8Ctl.Start_OrStop_Prisoners(isStarting: true);
        }
    }
}
