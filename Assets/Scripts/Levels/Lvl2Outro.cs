using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using StarterAssets;
using UnityEngine.AI;
using UnityEngine.Animations.Rigging;
using UnityEngine.Animations;
using UnityEngine.VFX;
using System.Net.Security;

public class Lvl2Outro : MonoBehaviour, IStartCutscene
{
    [SerializeField] private LevelController cntrllr;
    [SerializeField] private GlobalControl _globalControl;
    private CameraSequence _camSeq;
    public GlobalControl globalControl { get => _globalControl; set => _globalControl = value; }
    public CameraSequence CamSeq { get => _camSeq; set => _camSeq = value; }

    [SerializeField] private float shot1Time, shot2Time, shot3Time, shot4Time, shot5Time, shot6Time;
    public Transform Outro_Shot1StartPos;
    public Transform Outro_Shot1EndPos;
    public GameObject Outro_Shot1FocusObj;
    public Transform Outro_Shot2StartPos;
    public Transform Outro_Shot2EndPos;
    public GameObject Outro_Shot2FocusObj;
    public Transform Outro_Shot3StartPos;
    public Transform Outro_Shot3EndPos;
    public GameObject Outro_Shot3FocusObj;
    public Transform Outro_Shot4StartPos;
    public Transform Outro_Shot4EndPos;
    public GameObject Outro_Shot4FocusObj;
    public Transform Outro_Shot5StartPos;
    public Transform Outro_Shot5EndPos;
    public GameObject Outro_Shot5FocusObj;
    public Transform Outro_Shot6StartPos;
    public Transform Outro_Shot6EndPos;
    public GameObject Outro_Shot6FocusObj;

    public GameObject Sarge;
    public GameObject SargeCinematic;
    public GameObject Grimm;
    public GameObject BazookaMan;
    public GameObject Huey;
    public Transform Grimm_SpawnsHere_InOutro;
    public Transform Sarge_SpawnsHere_InOutro;
    public ParticleSystem BridgeDebris;
    public MiniMap MiniMap;

    [SerializeField] private Transform hueyOutroGoalPos1, hueyOutroGoalPos2, hueyOutroGoalPos3, hueyOutroGoalPos4;
    [SerializeField] private MultiAimConstraint grimmHeadAiming;
    [SerializeField] private MultiAimConstraint sargeHeadAiming;
    [SerializeField] private MultiAimConstraint bazookaman_ChestAim;
    [SerializeField] private Transform where_SargesFace_WillBe;
    [SerializeField] private Transform where_GrimmsFace_WillBe;
    [SerializeField] private GameObject rocket_PS;
    [SerializeField] private GameObject bridgeReg;
    [SerializeField] private GameObject bridgeDestroyed;

    private Animator cinematicSargeAnim;
    private Animator grimmAnim;
    private Animator bazookaManAnim;
    private FollowSarge grimmFollowSargeScript;
    private SargeCinematic sargeCinematicScript;
    private RigBuilder grimmRB;
    private RigBuilder sargeRB;
    private RigBuilder bazookaManRB;
    private SoldierEngageEnemy bazookaAction;
    private ThirdPersonController sargeController;
    private int _animIDSargeAnimClimbIntoHuey;
    private int _animIDGrimmClimbIntoHuey;
    private int _animIDGrimmNoddsHead;
    private int _animISargeNoddsHead;

    private string str1, str2, str3;
    private float t1, t2, t3;

    // Start is called before the first frame update
    void Start() {
        if (!Sarge.TryGetComponent<ThirdPersonController>(out sargeController))
            Debug.LogError("Sarge should have a ThirdPersonController component!");
        if (!SargeCinematic.TryGetComponent<SargeCinematic>(out sargeCinematicScript))
            Debug.Log("Cinematic Sarge needs a SargeCinematic script!");
        if (!SargeCinematic.TryGetComponent<Animator>(out cinematicSargeAnim))
            Debug.LogError("Sarge's cinematic doppelganger needs an Anim!");
        if (!BazookaMan.TryGetComponent<Animator>(out bazookaManAnim))
            Debug.LogError("BazookaMan needs an Anim!");
        if (!SargeCinematic.TryGetComponent<RigBuilder>(out sargeRB))
            Debug.LogError("Sarge Cinematic needs a RigBuilder!");
        if (!Grimm.TryGetComponent<RigBuilder>(out grimmRB))
            Debug.LogError("Grimm needs a RigBuilder!");
        if (!BazookaMan.TryGetComponent<RigBuilder>(out bazookaManRB))
            Debug.LogError("BazookaMan needs a RigBuilder!");
        if (!BazookaMan.TryGetComponent<SoldierEngageEnemy>(out bazookaAction))
            Debug.LogError("BazookaMan needs an EngageEnemy script!");
        if (!Grimm.TryGetComponent<Animator>(out grimmAnim))
            Debug.LogError("Grimm needs an Anim!");
        if (!Grimm.TryGetComponent<FollowSarge>(out grimmFollowSargeScript))
            Debug.LogError("Grimm needs a FollowSarge script!");
        _animIDSargeAnimClimbIntoHuey = Animator.StringToHash("InOutro");
        _animIDGrimmClimbIntoHuey = Animator.StringToHash("LevelEnded");
        _animIDGrimmNoddsHead = Animator.StringToHash("IsHeadNodding");
        _animISargeNoddsHead = Animator.StringToHash("IsSargeHeadNodding");

        str1 = $"<color={_globalControl.playerHtml}>Sergeant Hawk</color> and <color={_globalControl.playerHtml}>Colonel Grimm</color> escape moments before the <color={_globalControl.playerHtml}>{_globalControl.playerCol} Base</color> is overrun by the <color={_globalControl.enemyHtml}>{_globalControl.enemyCol} Army</color>...";
        t1 = 16;
        str2 = $"Thanks for the rescue, <color={_globalControl.playerHtml}>Sarge</color>.";
        t2 = 4;
        t3 = 3.5f;
        str3 = $"Anytime, <color={_globalControl.playerHtml}>Colonel Grimm</color>. I wonder if the <color={_globalControl.playerHtml}>Bravo Company Commandos</color> are okay.";

        // Move the last two camera shots inside the huey. Reason that the scene isn't already organized that way is because I want all of the camera positions organized under the same parent.
        Outro_Shot5StartPos.parent = Huey.transform;
        Outro_Shot5StartPos.localPosition = new Vector3(0.437000006f, 0.860000014f, 1.32500005f);
        Outro_Shot5EndPos.parent = Huey.transform;
        Outro_Shot5EndPos.localPosition = new Vector3(0.430000013f, 0.860000014f, 1.78999996f);
        Outro_Shot6StartPos.parent = Huey.transform;
        Outro_Shot6StartPos.localPosition = new Vector3(-0.589999974f, 1.09099996f, 1.68200004f);
        Outro_Shot6EndPos.parent = Huey.transform;
        Outro_Shot6EndPos.localPosition = new Vector3(-0.689999974f, 0.95f, 1.48f);

        List<CameraShot> l = new List<CameraShot>() {
            new CameraShot(Outro_Shot1StartPos, Outro_Shot1EndPos, Outro_Shot1FocusObj, shot1Time),
            new CameraShot(Outro_Shot2StartPos, Outro_Shot2EndPos, Outro_Shot2FocusObj, shot2Time),
            new CameraShot(Outro_Shot3StartPos, Outro_Shot3EndPos, Outro_Shot3FocusObj, shot3Time),
            new CameraShot(Outro_Shot4StartPos, Outro_Shot4EndPos, Outro_Shot4FocusObj, shot4Time),
            new CameraShot(Outro_Shot5StartPos, Outro_Shot5EndPos, Outro_Shot5FocusObj, shot5Time, isRelativeToParent: true),
            new CameraShot(Outro_Shot6StartPos, Outro_Shot6EndPos, Outro_Shot6FocusObj, shot6Time, isRelativeToParent: true),
        };
        CamSeq = new CameraSequence(l);
    }

    private IEnumerator SetActive_AssholeWithBazooka() {
        BazookaMan.SetActive(true);
        var timeToSpawn = shot1Time + shot2Time + shot3Time + shot4Time - 3f;
        yield return new WaitForSeconds(timeToSpawn);

        bazookaManAnim.enabled = false;
        var data = bazookaman_ChestAim.data.sourceObjects;
        var aimAndMiss = new GameObject("aimAndMiss");
        aimAndMiss.transform.position = Huey.transform.position + Vector3.forward * .5f + Vector3.right *.5f;
        data.SetTransform(0, aimAndMiss.transform);
        bazookaman_ChestAim.data.sourceObjects = data;
        bazookaManAnim.enabled = true;
        bazookaManRB.Build();

        bazookaManAnim.SetBool("Engaged", true);
        bazookaAction._aimDir = (aimAndMiss.transform.position - bazookaAction.weaponData.transform.position).normalized * 5f; // speed it up so it can be seen in time.
        bazookaAction._aimAtObj = aimAndMiss;
        rocket_PS.transform.localScale *= 3f;
        bazookaAction.FireAShot();
    }

    private IEnumerator Parent_CinematicCam_ToHuey() {
        yield return new WaitForSeconds(shot1Time + shot2Time + shot3Time + shot4Time);
        globalControl.ChangeParent_OfCinematicCam(Huey);
    }

    private IEnumerator Regulate_Hueys_Movement() {
        yield return new WaitForSeconds(shot1Time);// wait for Sarge and Grimm to climb into the chopper
        StartCoroutine(cntrllr.Move_Obj_AlongPath(Huey, 
            new List<Transform>() { hueyOutroGoalPos1, hueyOutroGoalPos2, hueyOutroGoalPos3, hueyOutroGoalPos4 }, 
            new List<float>() { shot2Time, shot3Time, shot4Time, shot5Time + shot6Time }
            ));
    }

    private IEnumerator Cinematic_CamControl() {
        globalControl.SetActive_CinematicCam(true);
        foreach (CameraShot cs in CamSeq.shots) {
            globalControl.NewShot_ForCinematicCam(cs);
            while (!globalControl.ReadyForNextCamShot)
                yield return null;
        }
        End_Cutscene(0);
    }

    private IEnumerator Characters_InteractWith_EachOther() {
        yield return new WaitForSeconds(shot1Time);
        grimmAnim.enabled = false;
        var data = grimmHeadAiming.data.sourceObjects;
        data.SetTransform(0, where_SargesFace_WillBe);
        grimmHeadAiming.data.sourceObjects = data;
        grimmAnim.enabled = true;
        grimmRB.Build();

        grimmAnim.SetLayerWeight(1, 1f);
        grimmAnim.SetBool(_animIDGrimmNoddsHead, true);

        cinematicSargeAnim.enabled = false;
        var sargeData = sargeHeadAiming.data.sourceObjects;
        sargeData.SetTransform(0, where_GrimmsFace_WillBe);
        sargeHeadAiming.data.sourceObjects = sargeData;
        cinematicSargeAnim.enabled = true;
        sargeRB.Build();

        cinematicSargeAnim.SetLayerWeight(2, 1f);
        cinematicSargeAnim.SetBool(_animISargeNoddsHead, true);
    }

    private IEnumerator BlowUp_Bridge() {
        var timeTillDetonation = shot1Time + shot2Time + shot3Time + shot4Time - 4f;
        yield return new WaitForSeconds(timeTillDetonation);
        bridgeReg.SetActive(false);
        bridgeDestroyed.SetActive(true);

        BridgeDebris.Play();
        var fieryExpl = Instantiate(GameObject.Find("FieryExplosion_VE"));
        fieryExpl.name = "Julia Burch";
        fieryExpl.transform.position = BridgeDebris.transform.position;
        fieryExpl.transform.localScale *= 10f;
        if (!fieryExpl.TryGetComponent<VisualEffect>(out VisualEffect expl))
            Debug.LogError("The fiery explosion object needs a VisualEffect!");
        if (!fieryExpl.TryGetComponent<AudioSource>(out AudioSource audio))
            Debug.LogError("The fiery explosion object needs a AudioSource!");
        audio.Play();
        expl.enabled = true;
        expl.Play();
    }

    private IEnumerator Finish_CutScene() {
        yield return new WaitForSeconds(shot1Time + shot2Time + shot3Time + shot4Time + shot5Time + shot6Time);
        End_Cutscene(0);
    }

    private void OnTriggerEnter(Collider other) {
        if (string.Compare("Sarge", other.gameObject.name, System.StringComparison.OrdinalIgnoreCase) == 0) {
            foreach (Collider c in gameObject.GetComponents<Collider>())// no need for TryGetComponent, because if a trigger was entered, this this object necessarily has Colliders.
                c.enabled = false;
            if (!Sarge.TryGetComponent<Interactor>(out Interactor interactor))
                Debug.LogError("Sarge needs an Interactor component!");
            interactor.CutsceneController = this;
            interactor.CutsceneID = 2;
            sargeCinematicScript.TheLevelIsDone = true;
            Start_Cutscene(2);
        }
    }

    public void Run_Dialogue(string[] cards, float[] times, int faction) {
        globalControl.Run_DialogueSequence(cards, times, faction);
    }

    public void Start_Cutscene(int sceneID) {
        globalControl.SetActive_CinematicMode(true);
        MiniMap.gameObject.SetActive(false);
        Run_Dialogue(new string[] { str1, str2, str3 }, new float[] { t1, t2, t3 }, FactionHelper.Global_PlayerFactionSelection);

        StartCoroutine(SetActive_AssholeWithBazooka());
        StartCoroutine(BlowUp_Bridge());
        StartCoroutine(Characters_InteractWith_EachOther());
        StartCoroutine(Cinematic_CamControl());
        StartCoroutine(Parent_CinematicCam_ToHuey());
        sargeController.ResetAllMovement();
        grimmFollowSargeScript.StartOrStop_FollowingSarge(false);
        globalControl.Set_Visibility(false, Sarge);
        // The way I haVe things set up, SargeCinematic should have been LERPed here by now.
        globalControl.Set_Visibility(true, SargeCinematic);

        sargeCinematicScript.SetActive_AnimationRig(false, 0);
        //sargeCinematicScript.SetActive_AnimationRig(true, 1);
        sargeCinematicScript.SetActive_NavMeshAgent(false);
        cinematicSargeAnim.SetTrigger(_animIDSargeAnimClimbIntoHuey);
        SargeCinematic.transform.position = Sarge_SpawnsHere_InOutro.position;
        SargeCinematic.transform.rotation = Sarge_SpawnsHere_InOutro.rotation;
        SargeCinematic.transform.parent = Huey.transform;
        if (!Grimm.TryGetComponent<NavMeshAgent>(out NavMeshAgent grimmNMA))
            Debug.LogError($"{gameObject.name} needs a NavMeshAgent component!");
        grimmNMA.enabled = false;
        grimmAnim.SetTrigger(_animIDGrimmClimbIntoHuey);
        Grimm.transform.position = Grimm_SpawnsHere_InOutro.position;
        Grimm.transform.rotation = Grimm_SpawnsHere_InOutro.rotation;
        Grimm.transform.parent = Huey.transform;
        //StartCoroutine(Move_CamSpots_InsideHuey());
        StartCoroutine(Regulate_Hueys_Movement());
        StartCoroutine(Finish_CutScene());
    }

    public void End_Cutscene(int sceneID) {
        Reset_Sarge_OnMiniMap();
        StopAllCoroutines();
        globalControl.SetActive_CinematicCam(false);
        globalControl.SetActive_CinematicMode(false);
        globalControl.EndMission(didSargeSucceed: true, lvlPlayed: 2);
    }

    public void Reset_Sarge_OnMiniMap() {
        if (Sarge.TryGetComponent<MiniMapMember>(out MiniMapMember mmm))
            mmm.Remove_Member_FromMiniMap();
    }
}
