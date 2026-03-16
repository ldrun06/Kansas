using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BootCampDummyHealth : Health {
    private bool haveIBeenHitYet;
    private Quaternion endRotation;
    private Renderer dummyRenderer;
    [SerializeField] private float rotationAmountAfterGettingShot;
    [SerializeField] private float timeInFramesToFallDown;

    private void Start() {
        gameObject.TryGetComponent_LogErrorOtherwise<Renderer>(out dummyRenderer, $"{gameObject.name}: I need a renderer component!");
    }

    private void Update() {
        if (CheckAmIDying())
            StartDeath(0);
    }

    public override void StartDeath(int animID) {
        if (!haveIBeenHitYet) {
            haveIBeenHitYet = true;
            //Debug.Log("Starting death anim from BootcampDummyHealth");
            if (SourceOfExplosion != null) {
                //ASSUMES that the first childe of this object is its death clone.
                transform.GetChild(0).gameObject.SetActive(true);
                dummyRenderer.enabled = false;

                Vector3 explDir = SourceOfExplosion.transform.position - transform.position;
                float frontOrBehind = Vector3.Dot(transform.forward, explDir);
                float leftOrRight = Vector3.Dot(transform.right, explDir);
                if (Mathf.Abs(frontOrBehind) > Mathf.Abs(leftOrRight)) {
                    if (frontOrBehind > 0)
                        LastHitDir = 0;
                    else
                        LastHitDir = 3;
                }
                else {
                    if (leftOrRight > 0)
                        LastHitDir = 2;
                    else
                        LastHitDir = 1;
                }
            }
            switch (LastHitDir) {
                case 0: // in front
                    endRotation = Quaternion.Euler(transform.rotation.eulerAngles.x - rotationAmountAfterGettingShot, transform.rotation.eulerAngles.y, transform.rotation.eulerAngles.z);
                    break;
                case 1: // hit from the left
                    endRotation = Quaternion.Euler(transform.rotation.eulerAngles.x, transform.rotation.eulerAngles.y, transform.rotation.eulerAngles.z - rotationAmountAfterGettingShot);
                    break;
                case 2: // hit from the right
                    endRotation = Quaternion.Euler(transform.rotation.eulerAngles.x, transform.rotation.eulerAngles.y, transform.rotation.eulerAngles.z + rotationAmountAfterGettingShot);
                    break;
                case 3: // hit from behind
                    endRotation = Quaternion.Euler(transform.rotation.eulerAngles.x + rotationAmountAfterGettingShot, transform.rotation.eulerAngles.y, transform.rotation.eulerAngles.z);
                    break;
                default: // probably a flamethrower or a bomb.
                    break;
            }
            //transform.Rotate(fallingAxis, dir * rotationAmountAfterGettingShot, Space.Self);
            StartCoroutine(FallDown());
        }
    }

    public override void StartDeathAnimation(int animID) {
        // no need for this object.
    }

    private IEnumerator FallDown() {
        Quaternion startRotation = transform.rotation;
        float slerpProportion;
        float numFramesSlerped = 0f;
        while (numFramesSlerped < timeInFramesToFallDown) {
            slerpProportion = ++numFramesSlerped / timeInFramesToFallDown;
            transform.rotation = Quaternion.Slerp(startRotation, endRotation, slerpProportion);
            yield return null;
        }
        this.enabled = false;
    }
}
