using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Cinemachine;
using UnityEngine.Events;

/// <summary>
/// Receives the command from an exploding object to shake the camera that is referenced by this script.
/// Used by Player objects.
/// </summary>
public class CameraShakeReceiver : MonoBehaviour
{
    [SerializeField]
    public CinemachineVirtualCamera camReceivingShake;

    private float startingIntensity;
    private float shakeTimerTotal;
    private float shakeTimer;

    public void ShakeOwnedCamera(float intensity, float time) {
        var perlin =
            camReceivingShake.GetCinemachineComponent<CinemachineBasicMultiChannelPerlin>();
        perlin.m_AmplitudeGain = intensity;
        startingIntensity = intensity;
        shakeTimerTotal = time;
        shakeTimer = time;
    }

    private void Update() {
        if (shakeTimer > 0){
            shakeTimer -= Time.deltaTime;
            // timer over!
            CinemachineBasicMultiChannelPerlin perlin =
                camReceivingShake.GetCinemachineComponent<CinemachineBasicMultiChannelPerlin>();
            perlin.m_AmplitudeGain = Mathf.Lerp(startingIntensity, 0f, (1 - shakeTimer / shakeTimerTotal));
            
        }
    }
}
