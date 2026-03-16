using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Animations.Rigging;

public abstract class Health : MonoBehaviour
{
    public string AntiRespawnGUID;
    public bool _isExploding;
    public bool IsDrowning;
    protected bool _isBeingElectrocuted;
    public Coroutine fireDamageCoroutine;

    [SerializeField] public float MaxHealth;
    public float TimeRemainingOnFire;
    [SerializeField] private float fireDamageTimeInterval;
    [SerializeField] private float incrementalFireDmgAmt;
    [Tooltip("When a character is at 0 HP and died by fire.")]
    public bool _isDyingFromFire;
    [SerializeField] protected float fadeTime;
    public float _currHealth;
    [HideInInspector] public Animator _animator;
    public RigBuilder RigBuilder;
    [HideInInspector] public SetHumanoidOnFire _setHumanoidOnFire;
    /// <summary>
    /// So the character faces toward whatever is blowing up.
    /// </summary>
    public GameObject SourceOfExplosion;
    public GameObject HeWhoHitMeLast;
    /// <summary>
    /// References the direction from which the killing bullet came. '0' means in front.
    /// '1' means left, '2' means right', '3' means killed from behind. '-1' means
    /// unhurt.
    /// </summary>
    public int LastHitDir;
    public int _animIDHitDir;
    public int _animIDIsExploding;
    public bool StartedDeathYet;
    [HideInInspector] public int _animIDIsOnFire; // overriden somewhere, so must be public
    private int _animIDNonFieryDeath;
    protected int _animIDBeingElectrocuted;

    public bool IsBeingElectrocuted { get => _isBeingElectrocuted; set => _isBeingElectrocuted = value; }
    public bool IsDyingFromFire { get => _isDyingFromFire; set => _isDyingFromFire = value; }
    public bool IsExploding { get => _isExploding; set => _isExploding = value; }
    public float CurrHealth { get => _currHealth; set => _currHealth = value; }

    public void Initialize_Fields() {
        LastHitDir = -1;
        _isDyingFromFire = false;
        _isExploding = false;
        _animator = GetComponent<Animator>();
        _currHealth = MaxHealth;
        TimeRemainingOnFire = 0f;
        if (!TryGetComponent<SetHumanoidOnFire>(out _setHumanoidOnFire)) {
            Debug.LogWarning("Object '" + gameObject + "' does not have a component of type 'SetHumanoidOnFire'.");
        }
        if (!TryGetComponent<RigBuilder>(out RigBuilder))
            Debug.LogError($"{gameObject.name} needs a RigBuilder component!");
        _setHumanoidOnFire = GetComponent<SetHumanoidOnFire>();
    }

    public void SetAnimIDs() {
        _animIDHitDir = Animator.StringToHash("HitDir");
        _animIDIsExploding = Animator.StringToHash("ExplodingDeath");
        _animIDIsOnFire = Animator.StringToHash("FieryDeath");
        _animIDNonFieryDeath = Animator.StringToHash("NonFieryDeath");
        _animIDBeingElectrocuted = Animator.StringToHash("BeingElectrocuted");
    }

    public void Set_Hitter(GameObject heWhoHitMeLast) {
        HeWhoHitMeLast = heWhoHitMeLast;
    }

    public virtual void AdjustHealth(float diff) {
        CurrHealth += diff;
        //Debug.Log("AdjustHealth method: \n" + gameObject.name + "'s Health is now: " + _currHealth);
    }

    /// <summary>
    /// Selectively disables scripts and activates death animations. Then usually destroys the
    /// gameObject with a delay.
    /// </summary>
    /// <param name="animID"></param>
    public abstract void StartDeath(int animID);

    public bool CheckAmIDying() {
        if (_currHealth <= 0.0f) {
            if (TimeRemainingOnFire > 0f || _isDyingFromFire) {
                StartDeath(_animIDIsOnFire);
            }
            else if (_isExploding) {
                StartDeath(_animIDIsExploding);
            }
            else if (_isBeingElectrocuted)
                StartDeath(_animIDBeingElectrocuted);
            else
                StartDeath(_animIDNonFieryDeath);
            return true;
        }
        return false;
    }

    /// <summary>
    /// Wrapper method to enable destroying after a delay
    /// </summary>
    protected void DestroySelf() {
        Destroy(gameObject);
    }

    /// <summary>
    /// Starts a timer that causes damage over time. Timer is reset when this method is called.
    /// Not valid for tanks nor hueys.
    /// </summary>
    public virtual void Set_BeingDamagedByFire() {
        TimeRemainingOnFire = 3f;
        fireDamageCoroutine = StartCoroutine(FireDamage_OverTime());
    }

    public IEnumerator FireDamage_OverTime() {
        WaitForSeconds w = new WaitForSeconds(fireDamageTimeInterval);
        while (CurrHealth > 0f && TimeRemainingOnFire > 0f) {
            if (GlobalControl.IsPaused)
                yield return new WaitUntil(() => !GlobalControl.IsPaused);
            AdjustHealth(-incrementalFireDmgAmt);
            TimeRemainingOnFire -= fireDamageTimeInterval;
            //Debug.Log($"{gameObject.name}'s health: {_currHealth}, timeRemainingOnFire: {TimeRemainingOnFire}");
            if (CurrHealth <= 0f && TimeRemainingOnFire > 0f) //fire wasn't put out before he died
                _isDyingFromFire = true;
            yield return w;
        }
    }

    /// <summary>
    /// Non-fiery and exploding deaths are triggers.
    /// Fiery death is a bool.
    /// </summary>
    /// <param name="animID"></param>
    public abstract void StartDeathAnimation(int animID);

    protected IEnumerator FadeOut(Renderer rend) {
        var lt = rend.gameObject.AddComponent<Lifetime>();
        lt.doIDespawn = true;
        lt.timeToLive = fadeTime + .1f;
        lt.enabled = true;

        Color matColor = rend.material.color;
        float initialAlpha = rend.material.color.a;
        float alphaValue;
        float proportion = 0f;
        float timePassed = 0f;
        float goal = 0f;

        //while loop to decrement Alpha value until object is invisible
        while (rend.material.color.a > goal) {
            timePassed += Time.deltaTime;
            proportion = timePassed / fadeTime;
            alphaValue = Mathf.Lerp(initialAlpha, goal, proportion);
            //Debug.Log($"Health Diags: the material's colour's alpha is: {alphaValue}");
            rend.material.color = new Color(matColor.r, matColor.g, matColor.b, alphaValue);
            yield return null;
        }
        // Odd behaviour encountered. When I use Destroy(), the object is not consistently destroyed. There is about a
        // 50% likelihood of the object being destroyed when I do it that way.
        // Is this coroutine being interrupted at the end? Maybe, maybe, maybe.
    }
}
