using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Lvl5_BeginRescue : MonoBehaviour
{
    [SerializeField] private Lvl5Ctl lvl5Ctl;

    private void OnTriggerEnter(Collider other) {
        if (string.Compare(other.gameObject.name, "Sarge") == 0) {
            lvl5Ctl.RunRiffWarning();
            lvl5Ctl.IsTimerRunning = true;
            lvl5Ctl.SetStartTime();
            lvl5Ctl.m80smoke.Play();
            gameObject.TryGetComponent_LogErrorOtherwise<Collider>(out Collider c, $"{gameObject.name} I need a Collider component!");
            c.enabled = false;
        }
    }
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
