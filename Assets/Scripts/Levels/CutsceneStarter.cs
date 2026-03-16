using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CutsceneStarter : MonoBehaviour
{
    [SerializeField] private LevelController lvlCntrllr;
    [SerializeField] private int sceneID;
    private void OnTriggerEnter(Collider other) {
        if (string.Compare(other.gameObject.name,"Sarge", System.StringComparison.OrdinalIgnoreCase) == 0) {
            gameObject.TryGetComponent_LogErrorOtherwise<Collider>(out Collider c, $"{gameObject.name}: Why did you set up a CutsceneStarter without giving it a trigger?!");
            c.enabled = false;
            lvlCntrllr.Start_Cutscene(sceneID);
        }
    }
}
