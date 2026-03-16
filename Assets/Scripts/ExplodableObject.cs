using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.VFX;

public class ExplodableObject : Health
{
    [Tooltip("Uses GameObject.Find() to locate then instantiate an object at the location where this object exploded.")]
    [SerializeField] private string strPickupName;
    [Tooltip("A downward raycast is used to find where the ground/floor was when the object exploded. This offset is used to spawn" +
        " that pickup a certain distance above the ground/floor.")]
    [SerializeField] private float pickupOffsetFromGround;
    private bool isWeaponPickup;
    [SerializeField] private VisualEffect smoke;
    [SerializeField] private ParticleSystem woodenSplinters;
    // Start is called before the first frame update
    void Start()
    {
        isWeaponPickup = !string.IsNullOrEmpty(strPickupName);
    }

    public override void AdjustHealth(float diff) {
        CurrHealth = Mathf.Clamp(CurrHealth + diff, 0f, MaxHealth);
        if (_currHealth <= 0f) {
            StartDeath(0);
        }
    }

    public override void StartDeath(int animID) {
        StartDeathAnimation(0);
        var yDisToGround = getGroundLvl();

        var smk = Instantiate(smoke, transform.position, smoke.transform.rotation);
        smk.GetComponent<Lifetime>().doIDespawn = true;
        var ve = smk.GetComponent<VisualEffect>();
        ve.enabled = true;
        ve.Play();

        var splinters = Instantiate(woodenSplinters, transform.position, woodenSplinters.transform.rotation);
        splinters.gameObject.TryGetComponent_LogErrorOtherwise<Lifetime>(out Lifetime lt, $"{splinters.gameObject.name}: I need a Lifetime component!");
        lt.enabled = true;
        lt.doIDespawn = true;
        splinters.GetComponent<ParticleSystem>().Play();

        // weapon pickups should be elevated a little bit.
        float ypos = isWeaponPickup ? transform.position.y - yDisToGround + pickupOffsetFromGround : transform.position.y - yDisToGround;
        //Debug.Log($"{gameObject.name}: ExplodableObject diags: yDisToGround is {yDisToGround}");
        if (!string.IsNullOrEmpty(strPickupName) && yDisToGround != -1f) {
            var spawnPos = new Vector3(transform.position.x, ypos, transform.position.z);
            var a = Instantiate(GameObject.Find(strPickupName), spawnPos, new Quaternion(0f, 0f, 0f, 1f));
        }
        Destroy(gameObject);
    }

    public override void StartDeathAnimation(int animID) {
        // start particle simulations for debris and for explosion
    }

    private void Destroy_ExplodableObject() {
        if (TryGetComponent<Collider>(out Collider c)) {
            c.enabled = false;
        }
        Destroy(gameObject);
    }

    private float getGroundLvl() {
        gameObject.TryGetComponent_HardCodedErrorMsg<Collider>(out Collider coll);
        Vector3 centre = coll.Give_VerticalCentre_OfColliderer();
        bool b = Physics.Raycast(centre, Vector3.down, out RaycastHit hit, 10f, (1 << 6) | (1 << 0)); // Looking down for Ground (6) layer, and not looking past the ground.
        if (b)
            return hit.distance;
        Debug.Log($"ExplodableObject Diags: No idea how, but the raycast missed the ground.");
        return -1f;
    }
}
