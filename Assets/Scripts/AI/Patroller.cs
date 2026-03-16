using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class Patroller : MonoBehaviour {
    protected Health health;
    public List<Transform> Waypoints;
    protected Coroutine nav;
    protected int currWaypointIndex;
    protected EngageEnemy engageEnemy;
    protected FieldOfView fov;

    protected IEnumerator WaypointCoroutine() {
        WaitForSeconds wait = new WaitForSeconds(.1f);
        while (health.CurrHealth > 0f) {
            yield return wait;
            WaypointNav();
        }
    }

    protected void Init_Fields() {
        gameObject.TryGetComponent_LogErrorOtherwise<Health>(out health, $"{gameObject.name}: if I have no health, how do expect me to move along waypoints?!");
        gameObject.TryGetComponent_LogErrorOtherwise<EngageEnemy>(out engageEnemy, $"{gameObject.name}: I need an EngageEnemy component!");
        gameObject.TryGetComponent_LogErrorOtherwise<FieldOfView>(out fov, $"{gameObject.name}: I need an FOV component!");
    }

    /// <summary>
    /// Supposed to be called during a coroutine.
    /// </summary>
    protected abstract void WaypointNav();

    protected abstract void Stop_Or_Continue(bool settingToGo);

    protected virtual void FightingCheck_UpdateFrame() {
        if (fov.CanSeeEnemy && fov.SightedTarget != null) {
            //Debug.Log($"{gameObject.name}: I can see an enemy and that enemy is: {fov.SightedTarget.name}");
            Health h;
            if ((fov.SightedTarget.TryGetComponent<VisiblePoint>(out VisiblePoint vp) && (h = vp.CharactersHealthScript) != null) ||
                // first condition is if the NPC has sighted a character with a Visible script that has been set up with local Transforms. One of those transforms is the SightedTarget.
                fov.SightedTarget.TryGetComponent<Health>(out h)) {
                if (h.CurrHealth > 0f) {
                    //Debug.Log($"{gameObject.name} detected > 0 health in: {fov.SightedTarget.name}");
                    Stop_Or_Continue(settingToGo: false);
                    engageEnemy.Engaged = true;
                    engageEnemy.Fight_UpdateFrame(fov.SightedTarget.gameObject);
                }
                else { // he's not an 'enemy' anymore if he's dead
                    Stop_Or_Continue(settingToGo: true);
                    engageEnemy.Engaged = false;
                    fov.Set_CanSeeEn(false);
                }
            }
            else {
                Stop_Or_Continue(settingToGo: true);
                engageEnemy.Engaged = false;
            }
        }
        else if (health.CurrHealth > 0f){
            Stop_Or_Continue(settingToGo: true);
            engageEnemy.Engaged = false;
        }
    }
}
