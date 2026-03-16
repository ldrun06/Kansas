using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;
using UnityEngine.AI;

public class Lvl8_KillPrisSpawnSpider : MonoBehaviour
{
    [SerializeField] private Lvl8Ctl lvl8Ctl;
    [SerializeField] private GlobalControl _gc;
    [SerializeField] private TextMeshProUGUI shrapDeathText;
    [SerializeField] private float howLongDoesPrisLive;
    private void OnTriggerEnter(Collider other) {
        Debug.Log($"Lvl8_KillPrisSpawnSpider Diags: trigger entered by {other.gameObject.name}");
        if (other.gameObject.layer == 7) {

            if (other.gameObject.name.ToLower() == "shrap")
                shrapDeathText.text = $"<color={_gc.playerHtml}>Shrap</color> got turned into a spider!";

            if (other.gameObject.TryGetComponent<Health>(out Health h)) {
                h.AdjustHealth(-int.MaxValue);
            }

            lvl8Ctl.SpawnSpider();
        }
    }
}
