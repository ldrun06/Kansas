using StarterAssets;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.AI;

public abstract class LevelController : MonoBehaviour {
    [Tooltip("Testing these levels is a lot easier with checkpoints disabled. That's what this option is for." +
        "\nAlso for backward compatibility, since Checkpoints weren't implemented until Level 8 (Snow).")]
    [SerializeField] protected bool CheckpointsEnabled;
    [SerializeField] protected List<Checkpoint> checkpoints;
    [SerializeField] protected GlobalControl _gc;
    [SerializeField] protected GameObject Sarge;
    [SerializeField] protected Interactor sargeInteractor;
    [SerializeField] protected SargeCinematic sargeCinematicScript;

    [Header("Cutscenes")]
    [SerializeField] protected AudioClip cutsceneExplSFX;
    [SerializeField] protected AudioClip cutsceneWhistlingSFX;
    [SerializeField] protected float cutsceneCamShakeIntensity;
    [SerializeField] protected float cutsceneCamShakeTime;

    [Header("Other")]
    [SerializeField] protected StarterAssetsInputs starterAssetsInputs;
    public TextMeshProUGUI BackwardsTimer;
    public GameObject MiniMap;
    public bool IsTimerRunning { get; set; }

    public int NumSecondsInTimer { get; set; }

    protected float timeDelta;
    protected int secondsElapsed;
    protected float SargesFootstepVolumeSetting;
    protected bool loadedFromCheckpoint;
    [HideInInspector]
    public List<string> Objectives;

    [Tooltip("To conveniently destroy all of the intro cutscene objects in case player wants to skip cutscene.")]
    protected List<GameObject> cutsceneSpawns = new();
    [Tooltip("The AudioHandler's AudioSource component contains the gameplay music.")]
    [SerializeField] protected AudioHandler audioHandler;
    [Tooltip("When starting, these music clips are saved as the LevelController's AudioSource component's clip.")]
    [SerializeField] protected List<AudioClip> cutsceneMuzik;

    [SerializeField] protected List<Collider> zapperColls;
    [SerializeField] protected List<AudioSource> buzzingSFXs;
    [SerializeField] protected Material deactivatedZapperMat;

    public virtual void Run_Dialogue(string[] cards, float[] times, int faction) {
        _gc.Run_DialogueSequence(cards, times, faction);
    }

    public virtual void Run_MultiFactionDialogue(string[] cards, float[] times, int[] factions) {
        _gc.Run_MultiFaction_DialogueSequence(cards, times, factions);
    }

    public void Run_FlashDialogue_Sequence(string card, float time, int faction) {
        _gc.Run_FlashDialogue_Sequence(card, time, faction);
    }

    /// <summary>
    /// Calls a method to set IsTimerRunning to false when the counting is done.
    /// </summary>
    protected void UpdateClock_fromUpdateMethod() {
        if ((timeDelta += Time.deltaTime) > secondsElapsed+1) {
            secondsElapsed++;
            int secondsLeft = NumSecondsInTimer - secondsElapsed;
            int minutes = secondsLeft / 60;
            int seconds = secondsLeft % 60;
            BackwardsTimer.text = $"{minutes}:{seconds.ToString().PadLeft(2, '0')}";
            if (secondsLeft == 0) {
                Reset_Timer();
            }
        }
    }

    protected virtual IEnumerator Cinematic_CamControl(int start, int end, CameraSequence camSeq) {
        _gc.SetActive_CinematicCam(true);
        for (int i = start; i <= end; i++) {
            _gc.NewShot_ForCinematicCam(camSeq.shots[i]);
            while (!_gc.ReadyForNextCamShot)
                yield return null;
        }
    }

    protected IEnumerator Lerp_Obj_PosAndRot(Transform moveMe, Transform posRotStart, Transform posRotEnd, float timeItShouldTake) {
        float timeTaken = 0f;
        while (timeTaken < timeItShouldTake) {
            timeTaken += Time.deltaTime;
            moveMe.position = Vector3.Lerp(posRotStart.position, posRotEnd.position, timeTaken / timeItShouldTake);
            moveMe.rotation = Quaternion.Slerp(posRotStart.rotation, posRotEnd.rotation, timeTaken / timeItShouldTake);
            yield return null;
        }
    }

    public abstract void Start_Cutscene(int sceneID);

    public void Reset_Timer() {
        BackwardsTimer.text = "";
        IsTimerRunning = false;
        timeDelta = 0;
        secondsElapsed = 0;
    }

    public IEnumerator Move_Obj_AlongPath(GameObject obj, List<Transform> goals, List<float> movementTimes) {
        if (goals.Count != movementTimes.Count)
            Debug.LogError("The object's waypoints and travel times to each waypoint much match in quantity.");
        Vector3 oldPos, destPos;
        Quaternion oldRot, destRot;
        float timeMoved, timeForWholeMovement, lerpProportion;
        for (int i = 0; i < goals.Count; i++) {
            oldPos = obj.transform.position;
            destPos = goals[i].position;
            oldRot = obj.transform.rotation;
            destRot = goals[i].rotation;
            timeMoved = 0f;
            timeForWholeMovement = movementTimes[i];
            while (timeMoved <= timeForWholeMovement) {
                lerpProportion = timeMoved / timeForWholeMovement;
                obj.transform.position = Vector3.Lerp(oldPos, destPos, lerpProportion);
                obj.transform.rotation = Quaternion.Slerp(oldRot, destRot, lerpProportion);
                timeMoved += Time.deltaTime;
                yield return null; // move the obj a little more next frame.
            }
        }
    }

    public void Reset_Sarge_OnMiniMap() {
        if (!Sarge.TryGetComponent<MiniMapMember>(out MiniMapMember mmm))
            Debug.LogError($"{Sarge.name} needs a mini map member!");
        mmm.Remove_Member_FromMiniMap();
        mmm.SetUp_MiniMapImg();
    }

    protected void SetVisible_GameplaySarge(bool isSettingVisible) {
        //Sarge.TryGetComponent_HardCodedErrorMsg<Visible>(out Visible v);
        //v.SetCharacterVisible(isSettingVisible);
        //this should have been done to begin with, but the game has matured too much and this will break a shitload of cutsenes.
        Sarge.DoAction_Recursively_OnSelf_AndChildeObjects((obj) => {
            if (obj.TryGetComponent<Renderer>(out Renderer r))
                r.enabled = isSettingVisible;
        });
    }

    protected void Set_Visibility_OfSelf_AndChildeObjects(GameObject parent, bool amIBecomingVisible) {
        parent.DoAction_Recursively_OnSelf_AndChildeObjects((obj) => {
            if (obj.TryGetComponent<Renderer>(out Renderer r))
                r.enabled = amIBecomingVisible;
        });
    }

    /// <summary>
    /// The moozikID is 1-based, not 0-based. I know, that's irregular and unexpected. Go suck a lemon.
    /// </summary>
    /// <param name="moozikID"></param>
    protected void PlayMuzik_IfAvailable(int moozikID) {
        AudioClip clip;
        if (cutsceneMuzik.Count >= moozikID && (clip = cutsceneMuzik[moozikID - 1]) != null && TryGetComponent<AudioSource>(out AudioSource src)) {
            src.clip = clip;
            src.Play();
        }
    }

    protected void StopMuzik_IfNeeded() {
        if (TryGetComponent<AudioSource>(out AudioSource src) && src.isPlaying)
            src.Stop();
    }

    /// <summary>
    /// ASSUMES that the textures are listed in the expected order: Tan, Green, Red, Blue, Grey.
    /// </summary>
    /// <param name="mat">The material whose texture we're adjusting.</param>
    /// <param name="texes">An array of Textures that we assumes to be in the correct order according to faction.</param>
    protected void SetTexture_AccordingToGivenFaction(Material mat, Texture[] texes, int faction) {
        mat.mainTexture = texes[faction];
    }

    protected virtual void StopAllCoroutines_Safely() {
        // add to this as-needed.
        StopAllCoroutines();
    }

    /// <summary>
    /// Adds to the cutscene spawns. Optionally starts a Coroutine to ensure the new object's rotation matches that of the posRot. Slerping is used
    /// for the rotation since Unity is not reliable at setting positions and rotations in one frame.
    /// </summary>
    /// <param name="template"></param>
    /// <param name="posRot"></param>
    /// <param name="nameInHierarchy"></param>
    /// <param name="doISlerp"></param>
    /// <param name="timeForRotation"></param>
    /// <returns></returns>
    protected GameObject SpawnCopy(GameObject template, Transform posRot, string nameInHierarchy, bool doISlerp = false, float timeForRotation = 1f) {
        var copy = GameObject.Instantiate(template, posRot);
        cutsceneSpawns.Add(copy);
        copy.transform.localPosition = Vector3.zero;
        if (doISlerp) {
            StartCoroutine(copy.transform.Slerp_Transform(posRot, timeForRotation));
        }
        copy.name = nameInHierarchy;
        return copy;
    }

    public void DisableTheZappers() {
        Renderer r;
        foreach (var c in zapperColls) {
            c.enabled = false;
            var p = c.transform.parent;
            if (p.gameObject.TryGetComponent<Renderer>(out r)) {
                var mymatarray = r.sharedMaterials;
                if (mymatarray.Length != 2) {
                    Debug.LogError($"{p.gameObject.name}: I must have two materials assigned to me!");
                }
                else {
                    mymatarray[1] = deactivatedZapperMat;
                    r.sharedMaterials = mymatarray;
                }
            }
        }
        foreach (var sfx in buzzingSFXs) {
            sfx.enabled = false;
        }
    }

    protected IEnumerator Lerp_HueySound(GameObject huey, float timeToLerp, float startVolumeLevel, float maxVolumeLevel) {
        huey.TryGetComponent_LogErrorOtherwise<AudioSource>(out AudioSource src, $"{huey.name} needs an AudioSource component!");
        src.volume = startVolumeLevel;
        src.enabled = true;
        src.Play();
        float timeElapsed = 0f, proportion = 0f;
        while (timeElapsed < timeToLerp) {
            proportion = timeElapsed / timeToLerp;
            src.volume = Mathf.Lerp(startVolumeLevel, maxVolumeLevel, proportion);
            timeElapsed += Time.deltaTime;
            yield return null;
        }
    }

    protected IEnumerator SetFloatToZero_WhenPointReached(Animator anim, Transform destination, float minDistance, int animID) {
        yield return new WaitUntil(() => Vector3.Distance(anim.transform.position, destination.position) <= minDistance);
        anim.SetFloat(animID, 0f);
    }

    protected void CheckpointCheck() {
        loadedFromCheckpoint = GlobalControl.NumCheckpointsReached > 0;
        if (CheckpointsEnabled && loadedFromCheckpoint) {
            Debug.Log($"LevelController Diags: loaded from checkpoint. GlobalControl.NumCheckpointsReached: " +
                $"{GlobalControl.NumCheckpointsReached}.");
            Checkpoint chckpnt = checkpoints[GlobalControl.NumCheckpointsReached - 1];
            Transform start = chckpnt.SpawnSpot;
            Sarge.transform.SetPositionAndRotation(start.position, start.rotation);
            _gc.Set_CurrObjective_Location(chckpnt.ObjectiveLocation.position);
            _gc.Run_FlashDialogue_Sequence(Objectives[chckpnt.ObjectiveID], 10f, FactionHelper.Global_PlayerFactionSelection);
            // cutscenes are skipped if we loaded from a checkpoint. Minimap is normally activated at the end of cutscenes.
            MiniMap.SetActive(true);

            audioHandler.Change_MoozikClip(chckpnt.moozikAtThisPoint);
            audioHandler.Start_OrStop_Moozik(isStarting: true, 60f);

            Reset_Sarge_OnMiniMap();
        }
    }
}
