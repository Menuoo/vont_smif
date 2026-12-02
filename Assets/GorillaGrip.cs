using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class GorillaGrip : MonoBehaviour
{
    public LayerMask none;
    public LayerMask all;

    public BoxCollider coll;
    public XRSocketInteractor socket;
    public GameObject otherGripper;

    // Start is called before the first frame update
    void Start()
    {
        Release();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void Grab()
    {
        otherGripper.transform.localRotation = Quaternion.Euler(0, 0, 0);
        socket.enabled = true;
        coll.excludeLayers = all;
    }

    public void Release()
    {
        otherGripper.transform.localRotation = Quaternion.Euler(0, -16f, 0);
        socket.enabled = false;
        coll.excludeLayers = none;
    }
}
