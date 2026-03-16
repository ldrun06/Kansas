using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class ElectrifiedDeathClone : MonoBehaviour
{
    [SerializeField] private Transform RightHand;

    [Header("Dummy Weapons")]
    [SerializeField] private GameObject dummyM16a1;
    [SerializeField] private GameObject dummyShotgun;
    [SerializeField] private GameObject dummySnprRfl;
    [SerializeField] private GameObject dummyGrenLauncher;
    [SerializeField] private GameObject dummyMgun;
    [SerializeField] private GameObject dummyMortLauncher;
    [SerializeField] private GameObject dummyFlmthrwr;
    [SerializeField] private GameObject dummyBazooka;
    [SerializeField] private GameObject dummyMinesweeper;

    public void Drop_DummyWeapon(string sargesWeaponName) {
        GameObject wpnDummy;
        switch (sargesWeaponName) {
            case "m16a1":
                wpnDummy = Instantiate(dummyM16a1, RightHand.position, RightHand.rotation);
                break;
            case "shotgun":
                wpnDummy = Instantiate(dummyShotgun, RightHand.position, RightHand.rotation);
                break;
            case "sniper-rifle":
                wpnDummy = Instantiate(dummySnprRfl, RightHand.position, RightHand.rotation);
                break;
            case "gren-launcher":
                wpnDummy = Instantiate(dummyGrenLauncher, RightHand.position, RightHand.rotation);
                break;
            case "machine-gun":
                wpnDummy = Instantiate(dummyMgun, RightHand.position, RightHand.rotation);
                break;
            case "mort-launcher":
                wpnDummy = Instantiate(dummyMortLauncher, RightHand.position, RightHand.rotation);
                break;
            case "flamethrower":
                wpnDummy = Instantiate(dummyFlmthrwr, RightHand.position, RightHand.rotation);
                break;
            case "bazooka":
                wpnDummy = Instantiate(dummyBazooka, RightHand.position, RightHand.rotation);
                break;
            case "minesweeper":
                wpnDummy = Instantiate(dummyMinesweeper, RightHand.position, RightHand.rotation);
                break;
            default:
                Debug.LogError($"{gameObject.name}: ElectrifiedDeathClone.Drop_DummyWeapon() was called with an invalid weapon name.");
                wpnDummy = new GameObject();
                break;

        }
        wpnDummy.name = "Sarge's Dropped Weapon";
        wpnDummy.layer = 3; // prevents the camera from rapidly moving when this object is spawned.
    }
}
