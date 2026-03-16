using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LightFlicker : MonoBehaviour
{
    // intensity ought to vary between 3 and 20
    private Light lght;
    [SerializeField] private float minIntensityChangeTimeInFrames;
    [SerializeField] private float maxIntensityChangeTimeInFrames;
    [SerializeField] private float minLightIntensity;
    [SerializeField] private float maxLightIntensity;
    private float begLightIntensityForThisSequence;
    private float endLightIntensityForThisSequence;
    private int progressInCurrentSequence, maxFramesInCurrentSequence, framesLeftTillRateChange;
    private float lerpProportion;
    void Start() {
        gameObject.TryGetComponent_LogErrorOtherwise<Light>(out lght, $"{gameObject.name}: I need a Light component to give out a fire flicker!");
        begLightIntensityForThisSequence = lght.intensity;
        framesLeftTillRateChange = 0;
    }

    // Update is called once per frame
    void Update()
    {
        if (framesLeftTillRateChange-- > 0) {
            lerpProportion = (float)++progressInCurrentSequence / (float)maxFramesInCurrentSequence;
            lght.intensity = Mathf.Lerp(begLightIntensityForThisSequence, endLightIntensityForThisSequence, lerpProportion);
            //Debug.Log($"The fraction is: {progressInCurrentSequence}/{maxFramesInCurrentSequence}");
        }
        else {
            framesLeftTillRateChange = maxFramesInCurrentSequence = (int) Mathf.Floor(Random.Range(minIntensityChangeTimeInFrames, maxIntensityChangeTimeInFrames));
            begLightIntensityForThisSequence = lght.intensity;
            endLightIntensityForThisSequence = Random.Range(minLightIntensity, maxLightIntensity);
            progressInCurrentSequence = 0;
        }
    }
}
