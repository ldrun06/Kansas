using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SwitchTrigger : MonoBehaviour
{
    GameObject _parent;
    public enum TriggerDir {
        Left=1,
        Front=2,
        Right=3,
        None = 4
    }
    public TriggerDir _triggerDir;

    // Start is called before the first frame update
    void Start() {
        _parent = gameObject.transform.parent.gameObject;
        // set the direction so we know which animation to play when Sarge activates switch
        if (gameObject.name.StartsWith('L')) {
            _triggerDir = TriggerDir.Left;
        }
        else if (gameObject.name.StartsWith('F')) {
            _triggerDir = TriggerDir.Front;
        }
        else if (gameObject.name.StartsWith('R')) {
            _triggerDir = TriggerDir.Right;
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter(Collider other) {
        if (other.gameObject.name == "Sarge") { // only Sarge should be flipping switches
            var interactor = other.gameObject.GetComponent<Interactor>();
            interactor.InteractWithMe = _parent.GetComponent<IInteractible>();
            interactor.TriggerTransform = transform;
            interactor.Dir = _triggerDir;
        }
    }

    private void OnTriggerExit(Collider other) {
        if (other.CompareTag("Player")) {
            var interactor = other.gameObject.GetComponent<Interactor>();
            interactor.ClearInputAction();
            interactor.TriggerTransform = null;
            interactor.Dir = TriggerDir.None;
        }
    }
}
