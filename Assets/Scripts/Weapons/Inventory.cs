using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Inventory : MonoBehaviour
{
    private Dictionary<string, int> myStuff;

    private void Awake() {
        myStuff = new Dictionary<string, int>() {
            { "m16a1", 30 }
        };
    }

    /// <summary>
    /// Adds or subtracts an item's quantity. Removes an item if the quantity has
    /// reached zero. Adds a new entry if not already present.
    /// </summary>
    /// <param name="itemName">The name of the item whose amount we're updating.</param>
    /// <param name="qty">The amount we're adding or subtracting.</param>
    /// <returns>The updated amount of this item in the inventory.</returns>
    public int UpdateInventory(string itemName, int qty) {
        int currQty = 0;
        if (myStuff.TryGetValue(itemName, out currQty)) {
            if (qty + currQty <= 0 && (string.Compare("m16a1", itemName, System.StringComparison.OrdinalIgnoreCase) != 0)) {  // the item has run out. m16a1 must stay in inventory
                myStuff.Remove(itemName);
                currQty = 0;
            }
            else
                myStuff[itemName] = (currQty += qty);
        }
        else {
            myStuff.Add(itemName, qty);
            currQty = qty;
        }
        return currQty;
    }

    /// <summary>
    /// Encapsulates the dictionary's 'TryGetValue' method.
    /// </summary>
    /// <param name="weaponName">What are we checking for.</param>
    /// <returns>A bool indicating whether the item is available.</returns>
    public bool Check_IfWeaponPresent(string weaponName) {
        return myStuff.TryGetValue(weaponName, out _);
    }

    /// <summary>
    /// Encapsulates the dictionary's 'TryGetValue' method, but also returns the integer
    /// found, if any. Removes an item if it's supply is out.
    /// </summary>
    /// <param name="weaponName"></param>
    /// <returns>The integer found, if any.</returns>
    public int Check_AmmoQuantity_RemoveIfOut(string weaponName) {
        if (myStuff.TryGetValue(weaponName, out int retVal)) {
            if (retVal <= 0)
                if (!myStuff.Remove(weaponName))
                    Debug.Log($"InventoryDiags: failed to remove {weaponName}");
            return retVal;
        }
        return 0;
    }
}
