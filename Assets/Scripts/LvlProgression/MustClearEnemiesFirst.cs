using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class MustClearEnemiesFirst : MonoBehaviour
{
    protected List<Health> EnemiesWhoMustBeEliminatedFirst;

    public bool EnemiesAreCleared() {
        foreach (Health h in EnemiesWhoMustBeEliminatedFirst) {
            if (h != null) {
                if (h.CurrHealth > 0) return false;
            }
        }
        return true;
    }

    protected void Initialize() {
        EnemiesWhoMustBeEliminatedFirst = new List<Health>();
    }
}
