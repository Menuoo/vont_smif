using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class HandHealth : MonoBehaviour
{
    public XRDirectInteractor interactor;
    public MaterialPropertyBlock block;
    public Renderer rend;
    [Range(0.0f, 1.0f)]
    public float health = 1f;

    // Start is called before the first frame update
    void Start()
    {
        if (block == null)
            block = new MaterialPropertyBlock();
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        ChangeHealth(0.05f * Time.fixedDeltaTime);
    }

    private void OnTriggerStay(Collider other)
    {
        Heatable hea = other.GetComponent<Heatable>();

        if (hea != null)
        {
            //Debug.Log(other.gameObject.name + "is fucking me");
            float temp = hea.temperature;
            if (temp > 0.3f)
                ChangeHealth(-0.1f * Time.fixedDeltaTime * temp * hea.strength);
        }
    }

    void ChangeHealth (float dmg)
    {
        health += dmg;
        health = Mathf.Clamp(health, 0f, 1f);

        block.SetFloat("_Smooth", (1f - health));
        rend.SetPropertyBlock(block);

        if (health < 0.3f)
            interactor.enabled = false;
        else 
            interactor.enabled = true;
    }

    void HandAnim(bool truth)
    { 
        
    }
}
