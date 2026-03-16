using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class Lvl8_BunkerAmbush : MonoBehaviour
{
    [SerializeField] private Door door;

    private void OnTriggerEnter(Collider other) {
        if (string.Compare(other.gameObject.name.ToLower(), "sarge") == 0) {
            StartCoroutine(door.Open_OrClose_Door(isOpening: true));
            GetComponent<Collider>().enabled = false;//we can safe use 'getcomponent' because this wouldn't have been triggered
            // unless this object has a collider.
        }
    }
}
