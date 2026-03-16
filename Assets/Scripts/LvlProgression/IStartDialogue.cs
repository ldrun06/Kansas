using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface IStartDialogue
{
    public GlobalControl globalControl { get; set; }

    public void Run_Dialogue(string[] cards, float[] times, int faction);

    public void Run_FlashDialogue_Sequence(string card, float time, int faction);
}
