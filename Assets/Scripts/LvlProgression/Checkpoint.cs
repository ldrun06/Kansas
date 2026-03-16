using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[ExecuteInEditMode]
public class Checkpoint : MonoBehaviour
{

    [SerializeField] private GlobalControl gc;

    [Tooltip("References the list of Objectives in the LevelController. 1-based, since my convention is to leave the zero index blank.")]
    public int ObjectiveID;
    public Transform SpawnSpot;
    public Transform ObjectiveLocation;
    public int CheckpointID;
    public AudioClip moozikAtThisPoint;
    private void OnTriggerEnter(Collider other) {
        if (other.gameObject.name.ToLower() == "sarge") {
            GlobalControl.NumCheckpointsReached = CheckpointID;
            gc.Run_FlashDialogue_Sequence("Checkpoint reached", 3f, FactionHelper.Global_PlayerFactionSelection);
            GetComponent<Collider>().enabled = false;
        }
    }
}
