using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq.Expressions;
using UnityEngine;

public class FlamethrowerTrigger : MonoBehaviour
{
    /// <summary>
    /// Set this bool when the flamethrower user fires the flamethrower.
    /// </summary>
    public bool isDamaging = false;
    public GameObject Owner;
    //private Dictionary<string, Health> victims;
    Func<Health, bool> isFlammable = h => h is PlayerHealth || h is AIHealth;
    public float flameReachDistance, flameReachRadius;

    private void Awake() {
        //victims = new();
    }

    // Start is called before the first frame update
    void Start()
    {
        isDamaging = false;
        //this.enabled = false;// to be enabled later on.
    }

    void Update() {
        //if (victims.Count > 0) {
        //    foreach (string key in victims.Keys) {
        //        if (victims[key].CurrHealth <= 0)
        //            victims.Remove(key);
        //        else
        //            victims[key].Set_BeingDamagedByFire();
        //    }
        //}

        if (isDamaging) {
            Debug.Log("FlmthrwrDiag: Checking now that it's damaging...");
            Vector3 end = transform.position + transform.forward * flameReachDistance;
            Collider[] hits = Physics.OverlapCapsule(transform.position, end, flameReachRadius, (1 << 7 | 1 << 3 | 1 << 13)); // 7 is 'People' layer, 3 is 'Player', 13 is 'Combustibles'.
            if (hits.Length > 0){
                Debug.Log("FlmthrwrDiag: We've got some flamethrower hits.");
                foreach (Collider c in hits) {
                    Debug.Log($"FlmthrwrDiag: Info about a hit: {c.gameObject.name}");
                    if (c.TryGetComponent<Health>(out Health h) && 
                        !GameObject.ReferenceEquals(h.gameObject, Owner) && // it's possible for NPCs to accidentally set themselves on fire.
                        isFlammable(h)) {
                        Debug.Log($"FlmthrwrDiag: {h.gameObject.name}'s got a health component. Now damaging it...");
                        h.Set_BeingDamagedByFire();
                    }
                    else if (c.TryGetComponent<Explosive>(out Explosive e)) {
                        Debug.Log($"FlmthrwrDiag: {e.gameObject.name}'s got an Explosive component. Now detonating it...");
                        e.Explode();
                    }
                }
            }
        }
    }

    private void OnTriggerEnter(Collider other) {
        //if (other.gameObject.TryGetComponent<Health>(out Health h)) {
        //    if (!(isFlammable(h)))
        //        return;// Vehicles obviously can't be hurt by flamethrowers.
        //    Debug.Log($"{h.gameObject.name}: I'm being hit by flames.");
        //    //victims.Add(id, h);
        //}
    }
}