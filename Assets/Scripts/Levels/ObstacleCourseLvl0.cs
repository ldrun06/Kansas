using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ObstacleCourseLvl0 : MonoBehaviour
{
    public bool IsEnd;
    public LevelController lvlCtl;
    [SerializeField] private int NumSecondsInTimer;

    [SerializeField] private Animator DoorToExplosivesRange;
    [SerializeField] private Animator DoorBackToFirstSection;
    [SerializeField] private Animator SwitchForDoorBackToFirstSection;
    [SerializeField] private Animator GrimmAnim;
    [SerializeField] private AudioSource GrimmLaugh;
    [SerializeField] private float DelayBeforeGrimmStopsLaughing;
    [SerializeField] private ObstacleCourseLvl0 ObstCourseBeginning;

    private void OnTriggerEnter(Collider other) {
        if (!IsEnd && string.Compare(other.gameObject.name, "Sarge", System.StringComparison.OrdinalIgnoreCase) == 0 && !lvlCtl.IsTimerRunning) {
            lvlCtl.IsTimerRunning = true;
            lvlCtl.NumSecondsInTimer = NumSecondsInTimer;
            SwitchForDoorBackToFirstSection.SetBool("FlipSwitch", false);// so cheaters can't run back to the end after failing the first time.
            DoorBackToFirstSection.SetBool("OpenDoor", false);
        }
        else if (IsEnd && string.Compare(other.gameObject.name, "Sarge", System.StringComparison.OrdinalIgnoreCase) == 0) {
            if (lvlCtl.IsTimerRunning) {
                DoThis_IfPlayerReachesEnd_BeforeTimerRunsOut();
            }
            else if (!DoorToExplosivesRange.GetBool("OpenDoor")){
                GrimmAnim.SetBool("IsLaughing", true);
                GrimmLaugh.Play();
                Invoke("Reset_Grimms_Laughing", DelayBeforeGrimmStopsLaughing);
            }
            lvlCtl.Reset_Timer();
        }
    }

    private void DoThis_IfPlayerReachesEnd_BeforeTimerRunsOut() {
        //Debug.Log("Running code for when the obstacle course is done.");
        DoorToExplosivesRange.SetBool("OpenDoor", true);
        gameObject.TryGetComponent_LogErrorOtherwise<Collider>(out Collider cEnd, $"{gameObject.name}: I need a Collider component!");
        ObstCourseBeginning.gameObject.TryGetComponent_LogErrorOtherwise<Collider>(out Collider cBegin, $"{ObstCourseBeginning.gameObject.name}: I need a Collider component!");
        cBegin.enabled = cEnd.enabled = false;
    }

    private void Reset_Grimms_Laughing() {
        GrimmLaugh.Stop();
        GrimmAnim.SetBool("IsLaughing", false);
    }
}
