using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Ciggy : MonoBehaviour
{
    public bool on;
    public Light light;
    public ParticleSystem system;

    // Start is called before the first frame update
    void Start()
    {
        OnOff(false);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void OnOff(bool on)
    {
        this.on = on;
        light.enabled = on;
        if (on)
            system.Play();
        else system.Stop();
    }
}
