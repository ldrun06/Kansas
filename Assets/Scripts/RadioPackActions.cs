using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Animations.Rigging;

public class RadioPackActions : MonoBehaviour {
    private bool _isDoneWithRadio;
    public bool IsDoneWithRadio { get { return _isDoneWithRadio; } set { _isDoneWithRadio = value; } }

    public GameObject rightHand;
    public GameObject radioPack;
    public Vector3 PositionOnSargesHand;
    public Quaternion OrientationOnSargesHand;
    public Vector3 SizeOnSargesHand;
    public Vector3 PositionOnSargesRadioPack;
    public Quaternion OrientationOnSargesRadioPack;
    public Vector3 SizeOnSargesPack;

    [SerializeField] private Transform receiver;
    // Start is called before the first frame update
    void Start()
    {
        radioPack.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void SetActive_RadioPack(bool isSettingActive) {
        IsDoneWithRadio = !isSettingActive;// we would set the radio pack's visibility either first or last.
        radioPack.SetActive(isSettingActive);
    }

    public void SetActive_PackAndReceiver(bool isSettingActive) {
        radioPack.SetActive(isSettingActive);
        receiver.gameObject.SetActive(isSettingActive);
    }

    public void GrabOrPutAway_RadioReceiver(bool isGrabbing) {
        if (isGrabbing) {
            // we remember where it was first before grabbing it
            receiver.SetParent(rightHand.transform);
            receiver.localPosition = PositionOnSargesHand;
            receiver.localRotation = OrientationOnSargesHand;
            receiver.localScale = SizeOnSargesHand;
            //now the receiver is in Sarge's left hand.
        }
        else {
            receiver.SetParent(radioPack.transform);
            receiver.localPosition = PositionOnSargesRadioPack;
            receiver.localRotation = OrientationOnSargesRadioPack;
            receiver.localScale = SizeOnSargesPack;
            // receiver is back on the backpack.
        }
    
    }
}
