using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;

public class ButtonOptions : MonoBehaviour, ISelectHandler, IDeselectHandler {
    [Tooltip("Something in Unity sets the transform's local scale to Vector3.zero some time around when OnSelect or OnEnable is called. This setting allows me to force the correct scale.")]
    [SerializeField] private Vector3 normalScale = Vector3.one;

    private bool selected;
    private float interval = 1f / 30f, maxScale = 1.3f, minScale = 0.8f;
    private void Start() {
        transform.localScale = normalScale;
    }

    private bool SizeCheck(float f) {
        return (f >= maxScale || f <= minScale);
    }

    private IEnumerator Sizing_Coroutine() {
        // we start with growth and not shrinkage.
        float lerpTarget = maxScale;
        float initialScaleFactor = minScale;
        float progress = 0f;
        float currScaleFactor;
        while (selected) {
            progress += interval;
            currScaleFactor = Mathf.Lerp(initialScaleFactor, lerpTarget, progress);
            transform.localScale = normalScale * currScaleFactor;
            if (SizeCheck(currScaleFactor)) { 
                if (lerpTarget == maxScale) {// were we growing
                    lerpTarget = minScale;
                    initialScaleFactor = maxScale;
                }
                else {
                    lerpTarget = maxScale;
                    initialScaleFactor = minScale;
                }
                progress = 0f;
            }
            yield return null;
            // For an unknown reason, this coroutine was only running once when the yield return was returning a WaitForSeconds. Maybe because it was only part of a second. But maybe not...
        }
    }

    /// <summary>
    /// Does NOT select the button. It only starts the custom options for it.
    /// </summary>
    public void OnInit() {
        selected = true;
        StartCoroutine(Sizing_Coroutine());
    }

    public void OnSelect(BaseEventData eventData) {
        selected = true;
        StartCoroutine(Sizing_Coroutine());
    }

    public void OnDeselect(BaseEventData eventData) {
        selected = false;
        transform.localScale = normalScale;
    }
}
