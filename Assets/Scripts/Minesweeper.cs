using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Minesweeper : MonoBehaviour
{
    private Coroutine _sweeping;
    private AudioSource detectSound;

    public Transform scannerSource;
    public float scanningRadius;

    private void Start() {
        detectSound = scannerSource.gameObject.GetComponent<AudioSource>();
    }

    public void Set_Sweeping(bool isSweeping) {
        if (isSweeping)
            _sweeping = StartCoroutine(SweepingRoutine());
        else {
            StopCoroutine(_sweeping);
            _sweeping = null;
        }
    }

    private IEnumerator SweepingRoutine() {
        var w = new WaitForSeconds(1.5f);
        while (true) {
            yield return w;
            Collider[] objects = Physics.OverlapSphere(scannerSource.position, scanningRadius);
            foreach (Collider c in objects) {
                if (c.gameObject.TryGetComponent<LandMine>(out LandMine lm) && !lm.IsDetected) {
                    lm.Set_Detected();
                    detectSound.Play();
                }
            }
        }
    }
}
