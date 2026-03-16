using System.Collections.Generic;
using UnityEngine;

public class SoldierFaction : Faction
{
    public Renderer body;

    [Tooltip("The material for this character's faction is applied to each of these objects.")]
    public List<GameObject> otherObjs;
    // Start is called before the first frame update
    void Start() {
        Set_Mat();
        if (body != null)
            body.material = mat;
        if (otherObjs != null) {
            foreach (GameObject g in otherObjs) {
                g.SetMaterial_ForSelf_AndChildrenRecursively(mat);
            }
        }
    }

    /// <summary>
    /// To abate this issue with "OnFootstep() has no receiver!" warnings.
    /// </summary>
    /// <param name="ae"></param>
    public void OnFootstep(AnimationEvent ae) {

    }
}