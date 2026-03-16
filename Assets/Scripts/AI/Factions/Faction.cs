using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class Faction : MonoBehaviour
    {
    public GlobalControl _globalControl;
    public int FactionAssignment { get => _factionAssignment; set => _factionAssignment = value; }
    public Material mat;
    public Material deathClone_mat;
    public Transform deathCloneParentTrnsfm;

    public int _factionAssignment;

    // Update is called once per frame
    void Update()
    {

    }
    public void Set_Mat() {
        if (gameObject.CompareTag("Friendly") || gameObject.CompareTag("Player")) {
            _factionAssignment = FactionHelper.Global_PlayerFactionSelection;
        }
        else if (gameObject.CompareTag("Hostile")) {
            _factionAssignment = FactionHelper.Global_EnemyFactionSelection;
        }
        else if (gameObject.CompareTag("Spy")) {
            _factionAssignment = FactionHelper.Global_SpyFactionSelection;
        }
        else if (gameObject.CompareTag("Prisoner")) {
            _factionAssignment = FactionHelper.Global_PrisonerFactionSelection;
        }
        else {
            Debug.LogError($"GameObject '{gameObject.name}' has been improperly tagged. Tags are needed to determine faction.");
            _factionAssignment = 0;
        }
        mat = GlobalControl.MaterialList[_factionAssignment];
        deathClone_mat = _globalControl.FadingMaterialList[_factionAssignment];
    }
}
