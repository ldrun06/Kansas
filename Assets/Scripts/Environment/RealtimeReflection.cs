using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RealtimeReflection : MonoBehaviour
{
    private ReflectionProbe probe;
    void Start()
    {
        if (!TryGetComponent<ReflectionProbe>(out probe)) {
            Debug.LogError($"{gameObject.name}: I'm supposed to have a ReflectionProbe component!");
        }
    }

    // Update is called once per frame
    void Update()
    {
        probe.RenderProbe();
    }
}
