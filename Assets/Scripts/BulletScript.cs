using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.VFX;

public class BulletScript : MonoBehaviour, IInteractible, IAffectCharacterHealth
{
    public bool isExplosive;
    public float AmountDamage;
    public float TravelSpeed;
    [Tooltip("Time to live for the puff of smoke when the bullet hits a target with a Health component.")]
    public float puffTTL;
    [Tooltip("Distance, as a percentage of 1, away from the hit that the puff of smoke spawns at. Makes the smoke more visible.")]
    [Range(0, 1)]
    public float puffSpawnDistance;
    public float AmountedHealthAffected { get => -AmountDamage; set => AmountDamage = value; }
    public VisualEffect puffOfSmoke;
    public GameObject HeWhoFiredMe;

    private Vector3 prevPos;
    private GameObject _marker;
    private GlobalControl GlobalControl;

    private void Start() {
        prevPos = transform.position;
        _marker = GameObject.Find("ShotMarker");
        GlobalControl = GameObject.Find("GlobalControl").GetComponent<GlobalControl>();
    }

    private void Update() {
        if (prevPos != transform.position) {
            float dis = Vector3.Distance(transform.position, prevPos);
            Vector3 dir = (transform.position - prevPos).normalized;
            if (Physics.Raycast(prevPos, dir, out RaycastHit hit, dis, ((1 << 0) | (1 << 3) | (1 << 6) | (1 << 7) | (1 << 10) | (1 << 13) | (1 << 16)))) {
                //Debug.Log($"BulletScript Diags: {gameObject.name}: detected raycasthit in: {hit.collider.gameObject.name}");
                // The 'LayerMask' means the raycast can only hit these layers: Default, Player, Ground, People, Vehicles, Combustibles, Bugs
                InteractWithObject(hit.collider.gameObject);
                BlowUp_IfPossible();
            }
        }
        prevPos = transform.position;
    }

    public void InteractWithObject(GameObject hit) {
        //Debug.Log($"{gameObject.name}: interacting with: {hit.name}");
        if (hit.TryGetComponent<Explosive>(out Explosive e)) {
            e.Explode();
        }
        Health h = null;
        if (hit.TryGetComponent<VisiblePoint>(out VisiblePoint vp))
            h = vp.CharactersHealthScript;
        if (h != null || hit.TryGetComponent<Health>(out h)){
            if ((h is ExplodableObject || h is TankHealth || h is HueyHealth) && !isExplosive)
                return; //bullets are not effective against tanks nor hueys nor boxes.

            var debris = Instantiate(GameObject.Find("DebrisWhenNPCHit_PS"));

            // particle system's material should be the same as the target's.
            if (!debris.TryGetComponent<ParticleSystem>(out ParticleSystem debrisPS))
                Debug.LogError("DebrisWhenNPCHit_PS should have a particle system!");
            var rendPS = debrisPS.GetComponent<ParticleSystemRenderer>();
            if (hit.TryGetComponent<Faction>(out Faction f))
                rendPS.sharedMaterial = GlobalControl.MaterialList[f.FactionAssignment];

            //debris appears where the bullet was last.
            debris.transform.position = transform.position;
            //despawn the debris object.
            var life = debris.AddComponent<Lifetime>();
            life.doIDespawn = true;
            life.timeToLive = 5f;

            //debris flies in general direction that the bullet travelled
            if (!debrisPS.TryGetComponent<ParticleSystemForceField>(out ParticleSystemForceField psff))
                Debug.LogError("DebrisWhenHit_PS needs a Particle System Force Field!");
            if (!TryGetComponent<Rigidbody>(out Rigidbody rb))
                Debug.LogError($"{gameObject.name} has no Rigidbody.");
            psff.directionX = rb.velocity.x;
            psff.directionZ = rb.velocity.z;

            //2-second long puff of smoke.
            var puff = Instantiate(GameObject.Find("PuffOfSmoke_VE"));
            var diff = -transform.forward * puffSpawnDistance;
            puff.transform.position = transform.position + diff;
            if (!puff.TryGetComponent<VisualEffect>(out VisualEffect ve))
                Debug.LogError($"{gameObject.name} needs to spawn an object with a VisualEffect component!");
            ve.enabled = true;// host object's VE is disabled to save memory.
            var puffTime = puff.AddComponent<Lifetime>();
            puffTime.doIDespawn = true;
            puffTime.timeToLive = puffTTL;

            h.Set_Hitter(HeWhoFiredMe);
            //Debug.Log($"BulletScript Diags: {gameObject.name}: adjusting the health of {h.gameObject.name}.");
            h.AdjustHealth(AmountedHealthAffected);

            var hitDir = transform.forward.normalized;
            var targFront = hit.transform.forward.normalized;
            // if the dot product is negative, then the bullet came from in front
            // if it's positive, it came from behind.
            var targRight = hit.transform.right.normalized;
            float frontOrBehind = Vector3.Dot(targFront, hitDir);
            float leftOrRight = Vector3.Dot(targRight, hitDir);// positive means shot came from left side

            var calculatedDir = -1;
            if (Mathf.Abs(frontOrBehind) > Mathf.Abs(leftOrRight)) { // front or back
                if (frontOrBehind < 0) // front
                    calculatedDir = 0;
                else
                    calculatedDir = 3;// hit from behind.
            }
            else { // more-so from left or right
                if (leftOrRight < 0) // came from right
                    calculatedDir = 2;
                else
                    calculatedDir = 1;
            }
            h.LastHitDir = calculatedDir;
        }
    }

    private void BlowUp_IfPossible() {
        if (TryGetComponent<Explosive>(out Explosive e))
            e.StartExplode(); // this method destroys the gameobject so we don't have to here.
        else 
            Destroy(gameObject);
    }

    private void OnTriggerEnter(Collider other) {
        // keeping these two variables for reference.
        // var apiMask = LayerMask.GetMask("Player", "Ground/Opaque", "Default", "People");// 201
        // var bitwiseMask = ((1) | (1 << 3) | (1 << 6) | (1 << 7) | (1 << 10) (1 << 13));
        int layer = other.gameObject.layer;
        if ( layer == 0 || //default layer
           layer == 3 || // player
           layer == 6 || // ground
           layer == 7 || // "people"
           layer == 10 || // "Vehicles"
           layer == 13 ){ // "Combustibles"
                InteractWithObject(other.gameObject);
                BlowUp_IfPossible();
         }
    }

    private void OnCollisionEnter(Collision collision) {
        Instantiate(puffOfSmoke, collision.GetContact(0).point, Quaternion.Euler(180f, 0f, 0f));
        puffOfSmoke.GetComponent<Lifetime>().doIDespawn = true;
        puffOfSmoke.GetComponent<VisualEffect>().enabled = true;
        //Debug.Log(gameObject.name + " collided with: " + collision.gameObject.name);
        BlowUp_IfPossible();
    }
}
