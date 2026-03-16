using Cinemachine;
using JetBrains.Annotations;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Represents one shot of a camera in a cinematic sequence.
/// </summary>
[System.Serializable]
public class CameraShot {
    public Transform startPos;
    public Transform endPos;
    public GameObject focusObj;
    public float time;
    [Tooltip("For when the camera needs to be moving along with another object.")]
    public bool IsRelativeToParentObject;

    public CameraShot(Transform sp, Transform ep, GameObject fo, float tm, bool isRelativeToParent = false)
    {
        startPos = sp;
        endPos = ep;
        focusObj = fo;
        time = tm;
        IsRelativeToParentObject = isRelativeToParent;
    }
}

/// <summary>
/// Represents all the data needed for the camera work in a cutscene.
/// </summary>
public class CameraSequence
{
    public List<CameraShot> shots;

    public CameraSequence(List<CameraShot> list)
    {
        shots = list;
    }
}
