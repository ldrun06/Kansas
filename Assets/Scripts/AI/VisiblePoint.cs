using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class VisiblePoint : MonoBehaviour
{
    public int FactionAssignment;

    [Tooltip("A reference to the Health script of the character who owns this visible point.")]
    public Health CharactersHealthScript;

    public Vector3 WorldSpacePos { get => transform.position; }
}
