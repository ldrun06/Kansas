using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Events;
using System;

public class Switch2Action : MonoBehaviour, IInteractible
{
    public GlobalControl globalControl;
    // Start is called before the first frame update
    void Start() {
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void InteractWithObject(GameObject player) {
        //Debug.Log("playing sound...");
        GetComponent<Animator>().SetTrigger("Activate");
        //globalControl.PlayFunnySound();
        player.GetComponent<PlayerHealth>().AdjustHealth(globalControl.LowHealthDamage);
    }
}
