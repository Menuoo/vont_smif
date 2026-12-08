using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SharpObject : MonoBehaviour
{
    public bool sharp = false;
    public Heatable heat;
    public Hammerable hamm;

    [Range(0f, 1f)]
    public float sharpness = 0f;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public float CalcSharpness()
    {
        sharpness = hamm.Completeness() * 0.5f + heat.smoothness * 0.5f;
        return sharpness;
    }
}
