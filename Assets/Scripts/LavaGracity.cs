using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LavaGracity : MonoBehaviour
{
    void OnTriggerEnter(Collider other)
    {
        Rigidbody rigid = other.GetComponent<Rigidbody>();
        rigid.useGravity = true;
        //rigid.AddForce(Vector3.up, ForceMode.Acceleration);
        rigid.velocity = rigid.velocity * 0.01f;
        
    }
    void OnTriggerExit(Collider other)
    {
        Rigidbody rigid = other.GetComponent<Rigidbody>();
        rigid.useGravity = true;
    }
}
