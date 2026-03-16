using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MusicUpdater : MonoBehaviour
{
    [SerializeField] public bool RequiresCompletedObjective;
    [Tooltip("The clip to change the MusicHandler to use. Leave this null if we want the music shut off at this point.")]
    [SerializeField] private AudioClip clip;
    [SerializeField] private AudioHandler handler;
    [SerializeField] private float delayBetweenReplays;
    [SerializeField] private bool AmIStillActiveAfterTriggering;

    public bool ObjectiveCompleted { get; set; }
    private void OnTriggerEnter(Collider other) {
        if (!RequiresCompletedObjective || ObjectiveCompleted) {
            if (string.Compare(other.gameObject.name, "Sarge", System.StringComparison.OrdinalIgnoreCase) == 0) {
                if (clip != null) {
                    handler.Change_MoozikClip(clip);
                    handler.Start_OrStop_Moozik(isStarting: true, delayBetweenReplays: delayBetweenReplays);
                }
                else {
                    handler.Start_OrStop_Moozik(isStarting: false, delayBetweenReplays: delayBetweenReplays);
                }
                GetComponent<Collider>().enabled = AmIStillActiveAfterTriggering;
            }
        }
    }
}
