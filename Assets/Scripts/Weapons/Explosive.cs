using UnityEngine;
using UnityEngine.VFX;

public abstract class Explosive : MonoBehaviour, IAffectCharacterHealth, IInteractible {
    [Tooltip("Fixes stack-overflow issue when explosive objects are blowing each other up.")]
    public bool HasExploded;
    public float explosionDelay;
    [SerializeField] public float cameraShakeRadius;
    [SerializeField] public float radius;
    [SerializeField] public VisualEffect explosionEffect;
    [Tooltip("For the area effect of the explosion, not the impact.")]
    [SerializeField] public LayerMask layerMasks;
    [SerializeField] private float _amountHealthAffected;
    public float AmountedHealthAffected { get => _amountHealthAffected; set => _amountHealthAffected = value; }

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void StartExplode() {
        Invoke("Explode", explosionDelay);
    }

    public void Explode() {
        HasExploded = true;
        InflictDamage();
        ShakeCamera();
        var expl = Instantiate(explosionEffect.gameObject, transform.position, explosionEffect.gameObject.transform.rotation);
        expl.GetComponent<Lifetime>().doIDespawn = true; // TTL should be set to 2 in the editor.
        expl.GetComponent<VisualEffect>().enabled = true;
        expl.GetComponent<AudioSource>().Play();
        Aftermath_OfExplosion();
        Destroy(gameObject);
    }

    protected void ShakeCamera() {
        Collider[] inRange = Physics.OverlapSphere(transform.position, cameraShakeRadius, layerMasks);
        foreach (Collider c in inRange) {
            if (c.gameObject.TryGetComponent<CameraShakeReceiver>(out CameraShakeReceiver csr)) {
                var distance = Vector3.Distance(transform.position, csr.gameObject.transform.position);
                var proportion = 1 - distance / cameraShakeRadius;
                csr.ShakeOwnedCamera(6f * proportion, .8f);
            }
        }
    }

    public void InflictDamage() {
        Collider[] inRange = Physics.OverlapSphere(transform.position, radius, layerMasks);
        foreach (Collider c in inRange) {
            if (c.gameObject.TryGetComponent<Health>(out Health h) && h.CurrHealth > 0) {
                //Debug.Log(gameObject.name + ": detected object with health: " + c.gameObject.name);
                InteractWithObject(c.gameObject);
            }
            if (c.gameObject.TryGetComponent<Explosive>(out Explosive e) && !e.HasExploded) {
                //Debug.Log($"{gameObject.name}: I detected an Explosive component in {e.gameObject.name}. Trying to detonate it.");
                e.Explode();
            }
        }
    }

    public void InteractWithObject(GameObject character) {
        var h = character.GetComponent<Health>();
        h.AdjustHealth(AmountedHealthAffected);
        //Debug.Log($"Explosive Diags: {gameObject.name}: adjusting the health of {character.name}");
        if (h.CurrHealth <= 0f) {
            h.IsExploding = true;
            var tempObject = new GameObject(gameObject.name + "-lookHereWhileDying");
            tempObject.transform.position = transform.position;
            h.SourceOfExplosion = tempObject;
        }
    }

    public abstract void Launch(Vector3 vel, bool isGhost);

    /// <summary>
    /// A fire, or a death clone, or something else that may happen after an explosion.
    /// </summary>
    protected abstract void Aftermath_OfExplosion();
}
