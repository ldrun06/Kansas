using System;
using System.Collections;
using System.Linq;
using System.Runtime.InteropServices;
using UnityEngine;

public static class MonobehaviourExtensions
{
    /// <summary>
    /// Gets the Unix Epoch time. Could be used as a random seed.
    /// </summary>
    /// <param name="m">The script that's using this extension.</param>
    /// <returns>The number of seconds that have elapsed since January 1st, 1970.</returns>
    public static int GetUnixEpoch(this MonoBehaviour m) {
        System.DateTime epochStart = new System.DateTime(1970, 1, 1, 0, 0, 0, System.DateTimeKind.Utc);
        return (int)(System.DateTime.UtcNow - epochStart).TotalSeconds;
    }

    public static T[] ConcatenateArrays<T>(this MonoBehaviour m, T[] t1, T[] t2) {
        var z = new T[t1.Length + t2.Length];
        t1.CopyTo(z, 0);
        t2.CopyTo(z, t1.Length);
        return z;
    }

    public static void DoAction_Recursively_OnSelf_AndChildeObjects(this GameObject obj, Action<GameObject> a) {
        foreach (Transform t in obj.transform)
            DoAction_Recursively_OnSelf_AndChildeObjects(t.gameObject, a);
        a(obj);
    }

    public static void SetMaterial_ForSelf_AndChildrenRecursively(this GameObject obj, Material mat) {
        if (obj.TryGetComponent<Renderer>(out Renderer r))
            r.material = mat;
        foreach (Transform t in obj.transform) {
            t.gameObject.SetMaterial_ForSelf_AndChildrenRecursively(mat);
        }
    }

    // Unity must have a short stack because the below method causes a StackOverflow exception.
    // The stack couldn't have been more than nine calls tall when the overflow occurred. Pathetic.
    // Keeping it though because I'm proud of its use of generics and funcs.
    //public static GameObject GetObjectByPredicateFromChildren<T>(this GameObject obj, T lookFor,  Func<T, GameObject, bool> predicate) {
    //    if (predicate(lookFor, obj)) {
    //        return obj;
    //    }
    //    else {
    //        foreach (Transform t in obj.transform) {
    //            return obj.GetObjectByPredicateFromChildren(lookFor, predicate);
    //        }
    //    }
    //    Debug.LogError("GlobalStuff Diags: MonobehaviourExtensions.GetObjectByPredicateFromChildren did not return an object.");
    //    return null;
    //}

    public static void Play_Footsteps(this MonoBehaviour m, AudioClip[] clips, float vol) {
        if (clips.Length > 0) {
            var index = UnityEngine.Random.Range(0, clips.Length);
            AudioSource.PlayClipAtPoint(clips[index], m.gameObject.transform.position, vol);
        }
    }

    /// <summary>
    /// Attempts to find a collider's mid-way point in world space. Best if the target has a CharacterController or CapsuleCollider.
    /// </summary>
    /// <param name="coll">The collider whose height we're finding the centre of.</param>
    /// <returns>The global-space position of the collider's centre.</returns>
    public static Vector3 Give_VerticalCentre_OfColliderer(this Collider coll) {
        var globalPos = coll.transform.position;
        if (coll is CapsuleCollider)
            return globalPos + (coll as CapsuleCollider).center;
        else if (coll.gameObject.TryGetComponent<CharacterController>(out CharacterController cc))
            return globalPos + cc.center;
        var size = coll.bounds.extents;
        return globalPos + Vector3.up * size.y *.5f;
    }

    public static Collider[] GetSurrounding_PeopleOrBugs(this MonoBehaviour m, float radius, LayerMask mask) {
        Transform t = m.gameObject.transform;
        return Physics.OverlapSphere(t.position, radius, mask).Where((c) => c.gameObject.name.ToLower() != "sarge").ToArray(); // we only want sarge's visible points to be shot at, not his root transform.
    }

    /// <summary>
    /// Used to detect VisiblePoints on a person that can be targetted individually. For example, if they're behind a waist-high box, this script makes it
    /// possible to target just the head.
    /// </summary>
    /// <param name="m"></param>
    /// <param name="radius"></param>
    /// <param name="peopleMask"></param>
    /// <param name="playerMask"></param>
    /// <returns></returns>
    public static Visible[] GetSurrounding_Visibles(this MonoBehaviour m, float radius, LayerMask playerMask) {
        Transform t = m.gameObject.transform;
        Func<Collider, bool> visibleObjectSelector = (c) => c.TryGetComponent<Visible>(out _);
        Func<Collider, Visible> visibleObjectGetter = (c) => c.GetComponent<Visible>();

        Collider[] d = Physics.OverlapSphere(t.position, radius, playerMask);
        //Debug.Log($"{m.gameObject.name}: Num objects in player mask in range: {d.Length}");
        Collider[] e = (Collider[]) d.Where(visibleObjectSelector).ToArray();
        //Debug.Log($"{m.gameObject.name}: Num objects that have a Visible component: {e.Length}");
        var f = e.Select<Collider, Visible>(visibleObjectGetter);
        //Debug.Log($"{m.gameObject.name}: Num objects the end up in the IEnumerable of Visibles: {f.Count()}");
        return f.ToArray();
        //Debug.Log($"{m.gameObject.name}: num objects that end up in the Visible array: {g.Length}");

        //Collider[] peopleInRange = ((peopleMask != default(LayerMask)) ? Physics.OverlapSphere(t.position, radius, peopleMask) : Array.Empty<Collider>());
        //Collider[] playerInRange = ((playerMask != default(LayerMask)) ? Physics.OverlapSphere(t.position, radius, playerMask) : Array.Empty<Collider>());


        // m.ConcatenateArrays<Visible>(c, g);
    }

    public static IEnumerator Invisibly_Lerp_Transform_ToAnother_Spot_WithOptionalAction(this MonoBehaviour m, Vector3 WorldSpacePos2, Transform t, float timeForWholeMovement, bool doIReappear = true, Action<GameObject, bool> optionalTempAction = null) {
        if (optionalTempAction != null)
            optionalTempAction(t.gameObject, true);
        t.gameObject.DoAction_Recursively_OnSelf_AndChildeObjects((obj) => {
            if (obj.TryGetComponent<Renderer>(out Renderer r))
                r.enabled = false;
        });
        yield return Lerp_Transform_ToAnotherSpot(t, WorldSpacePos2, timeForWholeMovement);
        t.gameObject.DoAction_Recursively_OnSelf_AndChildeObjects((obj) => {
            if (obj.TryGetComponent<Renderer>(out Renderer r))
                r.enabled = doIReappear;
        });
        if (optionalTempAction != null)
            optionalTempAction(t.gameObject, false);
    }

    public static IEnumerator Lerp_Transform_ToAnotherSpot(this Transform t, Vector3 WorldSpacePos2, float timeForWholeMovement) {
        float timeMoved = 0f;
        Vector3 oldPos = t.position;
        while (timeMoved <= timeForWholeMovement) {
            float lerpProportion = timeMoved / timeForWholeMovement;
            t.position = Vector3.Lerp(oldPos, WorldSpacePos2, lerpProportion);
            // Debug.Log($"LerpDiags: {t.gameObject} has moved by {Vector3.Distance(t.position, oldPos)}");
            timeMoved += Time.deltaTime;
            yield return null;
        }
        t.position = Vector3.Lerp(oldPos, WorldSpacePos2, 1f);
    }

    public static IEnumerator Slerp_Transform(this Transform t, Transform targetTransform, float timeForWholeMovement) {
        float timeMoved = 0f;
        Quaternion oldRot = t.rotation;
        Quaternion newRot = targetTransform.rotation;
        while (timeMoved <= timeForWholeMovement) {
            float lerpProportion = timeMoved / timeForWholeMovement;
            t.rotation = Quaternion.Slerp(oldRot, newRot, lerpProportion);
            //Debug.Log($"SlerpDiags: {t.gameObject} has rotated by {Quaternion.Angle(t.rotation, oldRot)}");
            timeMoved += Time.deltaTime;
            yield return null;
        }
        t.rotation = Quaternion.Slerp(oldRot, newRot, 1f);
    }

    public static IEnumerator Slerp_Transform(this Transform t, Quaternion newRot, float timeForWholeMovement) {
        float timeMoved = 0f;
        Quaternion oldRot = t.rotation;
        while (timeMoved <= timeForWholeMovement) {
            float lerpProportion = timeMoved / timeForWholeMovement;
            t.rotation = Quaternion.Slerp(oldRot, newRot, lerpProportion);
            //Debug.Log($"SlerpDiags: {t.gameObject} has rotated by {Quaternion.Angle(t.rotation, oldRot)}");
            timeMoved += Time.deltaTime;
            yield return null;
        }
        t.rotation = Quaternion.Slerp(oldRot, newRot, 1f);
    }

    public static void TryGetComponent_LogErrorOtherwise<T>(this GameObject obj, out T outObj, string msg) {
        if (!obj.TryGetComponent<T>(out outObj))
            Debug.LogError(msg);
    }

    public static void TryGetComponent_HardCodedErrorMsg<T>(this GameObject obj, out T outObj, string msg = "") {
        var logMsg = (string.IsNullOrEmpty(msg)) ? $"{obj.name}: I need a {typeof(T).Name} component!" : msg;
        if (!obj.TryGetComponent<T>(out outObj))
            Debug.LogError(logMsg);
    }
}
