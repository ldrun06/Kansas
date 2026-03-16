using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Lifetime : MonoBehaviour
{
    public float timeToLive;
    public bool doIDespawn;
    private void Start() { // this is called when the object is instantiated.
        if (doIDespawn) {
            //Debug.Log("Despawning... " + gameObject.name);
            Destroy(gameObject, timeToLive);
        }
    }
}
