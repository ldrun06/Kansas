using System.Collections;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MiniMap : MonoBehaviour
{
    [SerializeField] private Vector3 miniMapSpriteScale;

    public Tuple<Image, string> AddNewMember() {
        var a = Guid.NewGuid().ToString();
        var ret = new GameObject(a);
        ret.transform.parent = transform;
        ret.transform.localScale = miniMapSpriteScale;
        ret.transform.localPosition = Vector3.zero;
        return new Tuple<Image, string>(ret.AddComponent<Image>(), ret.name);
    }

    public void RemoveMember(string name) {
        gameObject.DoAction_Recursively_OnSelf_AndChildeObjects(
            (childe) => {
                if (string.Compare(name, childe.name, StringComparison.OrdinalIgnoreCase) == 0) {
                    childe.transform.SetParent(null);
                    Destroy(childe);
                }
            }
        );
    }
}
