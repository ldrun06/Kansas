using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class ShowSwitchActivationAreas : MonoBehaviour
{
    public GameObject StandingSpace1, StandingSpace2, StandingSpace3;
    public bool ShouldFlashingSquaresBeDeactivated;
    private Renderer StandingSpaceRen1, StandingSpaceRen2, StandingSpaceRen3;
    private bool IsSargeInThePerimeter;

    private void Start() {
        StandingSpace1.TryGetComponent_LogErrorOtherwise<Renderer>(out StandingSpaceRen1, $"{gameObject.name}: my switch activation areas need renderers!");
        StandingSpace2.TryGetComponent_LogErrorOtherwise<Renderer>(out StandingSpaceRen2, $"{gameObject.name}: my switch activation areas need renderers!");
        StandingSpace3.TryGetComponent_LogErrorOtherwise<Renderer>(out StandingSpaceRen3, $"{gameObject.name}: my switch activation areas need renderers!");

        StandingSpaceRen1.material.EnableKeyword("_EMISSION");
        StandingSpaceRen2.material.EnableKeyword("_EMISSION");
        StandingSpaceRen3.material.EnableKeyword("_EMISSION");
    }

    private void OnTriggerEnter(Collider other) {
        if (string.Compare(other.gameObject.name, "Sarge", System.StringComparison.OrdinalIgnoreCase) == 0) {
            IsSargeInThePerimeter = true;
            StartCoroutine(Flashing_Routine(Color.white));
        }
    }

    private void OnTriggerExit(Collider other) {
        if (string.Compare(other.gameObject.name, "Sarge", System.StringComparison.OrdinalIgnoreCase) == 0) {
            IsSargeInThePerimeter = false;//the coroutine should finish on its own once the while loop condition is false.
            if (ShouldFlashingSquaresBeDeactivated) {
                gameObject.TryGetComponent_LogErrorOtherwise<SphereCollider>(out SphereCollider sc, $"{gameObject.name}: I need a sphere collider so I know when to show the Player my trigger areas.");
                sc.enabled = false;
            }
        }
    }

    private IEnumerator Flashing_Routine(Color flashingColour) {
        float r = flashingColour.r, g = flashingColour.g, b = flashingColour.b, colourComponent = 0.02f, diff = .02f;
        StandingSpaceRen1.enabled = StandingSpaceRen2.enabled = StandingSpaceRen3.enabled = true;
        Material mat1 = StandingSpaceRen1.material;
        Material mat2 = StandingSpaceRen2.material;
        Material mat3 = StandingSpaceRen3.material;

        while (IsSargeInThePerimeter) {
            if (colourComponent <= 0f || colourComponent >= 1f)
                diff *= -1;
            colourComponent += diff;
            mat1.SetColor("_EmissionColor", new Color(colourComponent, colourComponent, colourComponent));
            mat2.SetColor("_EmissionColor", new Color(colourComponent, colourComponent, colourComponent));
            mat3.SetColor("_EmissionColor", new Color(colourComponent, colourComponent, colourComponent));
            yield return null;
        }
        StandingSpaceRen1.enabled = StandingSpaceRen2.enabled = StandingSpaceRen3.enabled = false;
    }
}
