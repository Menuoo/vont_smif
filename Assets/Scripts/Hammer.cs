using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngineInternal;

public class Hammer : MonoBehaviour
{
    [SerializeField] LayerMask alvinlayer;
    [SerializeField] AudioSource audioSrc;
    public Rigidbody rb;
    public float velocityRequirement = 5f;
    

    public float cooldown = 0.1f;
    bool ready = true;
    bool weAlvinInThismothafucka = false;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        //Debug.Log(rb.velocity.magnitude);
    }

    private void OnCollisionEnter(Collision collision)
    {
        //Debug.Log("fuck");
        if (!weAlvinInThismothafucka)
            return;

        Hammerable obj = collision.gameObject.GetComponent<Hammerable>();
        float power = collision.GetContact(0).impulse.magnitude;



        if (obj != null && ready && power > velocityRequirement)
        {
            Debug.Log("Impulse: " + power);
            float pitchFactor = obj.HammerThis(5f, collision.GetContact(0).point, collision.GetContact(0).impulse.normalized);
            audioSrc.pitch = 0.9f + 0.15f * pitchFactor;
            audioSrc.PlayOneShot(audioSrc.clip);

            ready = false;
            Invoke("Reload", cooldown);
        }
    }

    public void AlvIN(bool tf)
    {
        weAlvinInThismothafucka = tf;
        Debug.Log("we " + tf.ToString() + " alvin");
    }


    public void Reload()
    {
        Debug.Log("trigger reload");
        ready = true;
    }

}
