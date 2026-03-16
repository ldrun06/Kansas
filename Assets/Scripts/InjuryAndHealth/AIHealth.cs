using System;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Animations.Rigging;

public class AIHealth : Health
{
    [SerializeField] private float despawnDelay;
    [SerializeField] private float panicSpeed;
    [SerializeField] private AudioClip landingSFX;

    public GlobalControl GlobalControl;
    private FieldOfView fov;
    private Vector3 _panicMove;
    private Quaternion goalRotation; // to help with slerping his rotation while panicking.
    private CharacterController _movement;
    private CharControllerGravity _grav;
    private int panicFrameCount = -1; // to make sure he starts immediately when panicking

    // Start is called before the first frame update
    void Start() {
        SetHealth();
        if (TryGetComponent<CharControllerGravity>(out _grav))
            _grav.enabled = false;
        UnityEngine.Random.InitState(this.GetUnixEpoch() / gameObject.GetInstanceID());
        Initialize_Fields();
        SetAnimIDs();
        _panicMove = Vector2.zero;
        if (TryGetComponent<CharacterController>(out _movement)){// for the fiery death anim
            _movement.enabled = false;
        }
        TryGetComponent<FieldOfView>(out fov);
    }

    // Update is called once per frame
    void Update() {
        if (CheckAmIDying()) {
            CheckIf_ShouldBePanicking();
            if (_panicMove != Vector3.zero) {
                transform.rotation = Quaternion.Slerp(transform.rotation, goalRotation, Time.deltaTime * 10f);
                _movement.Move(_panicMove * Time.deltaTime * panicSpeed);
            }
        }
    }

    public override void StartDeath(int deathAnimID) {
        if (StartedDeathYet) return; // prevent future calls to this method. You can only die once!
        if (TryGetComponent<CapsuleCollider>(out CapsuleCollider c))
            c.enabled = false;//resolves an issue with bullets not passing over them when they're dead.

        /* Encountered a bizarre behaviour where the following compound if-check was being skipped altogether:
         * //else if(
         *    
        //    HeWhoHitMeLast.TryGetComponent<Faction>(out Faction hwhmlFaction) && 
        //    TryGetComponent<Faction>(out Faction myFactionBeforeIDied) &&
        //    hwhmlFaction.factionAssignment != myFactionBeforeIDied.factionAssignment) {// hopefully this can work for multiplayer, too.
        //      GlobalControl.KllCnt = 555;
        //}
         */

        if (HeWhoHitMeLast != null)
            if (HeWhoHitMeLast.CompareTag("Player"))
                if (HeWhoHitMeLast.TryGetComponent<Faction>(out Faction hwhmlFaction))
                    if (TryGetComponent<Faction>(out Faction myFactionBeforeIDied))
                        if (hwhmlFaction.FactionAssignment != myFactionBeforeIDied.FactionAssignment)
                            GlobalControl.KllCnt += 1;

        gameObject.DoAction_Recursively_OnSelf_AndChildeObjects(
            (obj) => { 
                if (obj.TryGetComponent<AudioSource>(out AudioSource src))
                    src.enabled = false;
            });

        GetComponent<RigBuilder>().enabled = false;
        _animator.SetInteger(_animIDHitDir, LastHitDir);
        StartDeathAnimation(deathAnimID);
        if (fov != null) {
            fov.CanSeeEnemy = false;
            fov.StopAllCoroutines();
            fov.enabled = false;
        }
        SoldierEngageEnemy eng;
        if (TryGetComponent<SoldierEngageEnemy>(out eng)) {
            eng.SetAimingTarget(null);
            eng.enabled = false;
        }
        // disabling the fov will in turn stop the character's engagement functions such
        // as facing toward the target and pointing his chest toward the target.
        Patrol p;
        if (TryGetComponent<Patrol>(out p))
            p.HaltNavigation();
        if (TryGetComponent<NavMeshAgent>(out NavMeshAgent nma))
            nma.speed = 0f;
        if (TryGetComponent<MiniMapMember>(out MiniMapMember mmm)) {
            mmm.CanStillBeOnMap = false;
            mmm.IsOnMap = false;
        }
        Invoke("DestroySelf", despawnDelay);
        StartedDeathYet = true;
    }

    private void CheckIf_ShouldBePanicking() {
        if (_isDyingFromFire) {//when AI is at 0hp and died by fire.
            _grav.enabled = true;
            if (++panicFrameCount % 200 == 0) { // change dirs every 200 frames
                var x = Mathf.Ceil(UnityEngine.Random.Range(-3, 2f));
                var y = Mathf.Ceil(UnityEngine.Random.Range(-3f, 2f));
                _panicMove = new Vector3(x, 0f, y);
                //Debug.Log("PanicMove: " + _panicMove);
                goalRotation = Quaternion.LookRotation(_panicMove, Vector3.up);
            }
        }
    }

    public override void StartDeathAnimation(int animID) {
        if (animID == _animIDIsOnFire) {
            despawnDelay = 12f;
            _grav.enabled = true;
            _movement.enabled = true;
            _animator.SetBool(animID, true);
            _setHumanoidOnFire.SetBody_OnFire();
        }
        else {
            _animator.SetTrigger(animID);
        }
        if (animID == _animIDIsExploding) {
            if (SourceOfExplosion != null) {
                //Debug.Log(gameObject.name + ": Trying to face toward blast.\n" + 
                    //"Trying to look at: " + SourceOfExplosion.name);
                // for an unknown reason, this is not rotating the character toward the explosion.
                transform.LookAt(SourceOfExplosion.transform, Vector3.up);
                Destroy(SourceOfExplosion);
            }
        }
    }

    public void OnLand() {
        if (landingSFX != null)
            AudioSource.PlayClipAtPoint(landingSFX, transform.position);
    }

    private void Stop_Panicking_AI(AnimationEvent ae) {
        enabled = false;
    }

    private void SetHealth() {
        switch (GlobalControl.AIHealth) {
            case (GlobalControl.AIHealthSetting.Low):
                MaxHealth = 10f;
                break;
            case (GlobalControl.AIHealthSetting.Medium):
                MaxHealth = 20f;
                break;
            case (GlobalControl.AIHealthSetting.High):
                MaxHealth = 40f;
                break;
            default:
                MaxHealth = 40f;
                break;
        }
    }
}
