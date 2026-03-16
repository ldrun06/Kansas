using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BugHealth : Health {
    private Animator _anim;
    private Bug_Controller _antController;
    private CharacterController _characterController;
    private AudioSource audioSource;
    
    [SerializeField] private AudioClip deathSFX;

    private int _animIDDying;
    // Start is called before the first frame update
    void Start() {
        gameObject.TryGetComponent_LogErrorOtherwise<Bug_Controller>(out _antController, $"{gameObject.name}: I need an Ant_Controller component!");
        gameObject.TryGetComponent_LogErrorOtherwise<CharacterController>(out _characterController, $"{gameObject.name}: I need a CharacterController component!");
        gameObject.TryGetComponent_LogErrorOtherwise<Animator>(out _anim, $"{gameObject.name}: I need an Animator component!");
        gameObject.TryGetComponent_LogErrorOtherwise<AudioSource>(out audioSource, $"{gameObject.name}: I need an AudioSource component!");
        _animIDDying = Animator.StringToHash("Dying");
    }
    public override void StartDeath(int animID) {
        //Debug.Log("Starting the ant's death anim");
        StartDeathAnimation(animID);
        _antController.enabled = false;
        _characterController.enabled = false;
        Destroy(gameObject, 5f);
        // play ant death SFX. clip needs to be changed because the audio source is normally meant for biting.
        audioSource.clip = deathSFX;
        audioSource.Play();
    }

    public override void StartDeathAnimation(int animID) {
        _anim.SetTrigger(animID);
    }

    // Update is called once per frame
    void Update()
    {
        if (!StartedDeathYet && CheckAmIDying()) {
            StartDeath(_animIDDying);
            StartedDeathYet = true;
        }
    }
}
