using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.PostProcessing;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PlayerHealth : MonoBehaviour
{
    public GameObject particles;
    public Image image;
    public PostProcessVolume volume;
    public Vignette vignette;

    [Range(0.0f, 1.0f)]
    public float health = 1f;
    bool loadOnce = true;

    public float delay = 2f;
    public float rem = 0f;

    List<Bleed> bleeds = new List<Bleed>();

    // Start is called before the first frame update
    void Awake()
    {
        GlobalVariables.ResetTimer();
        volume.profile.TryGetSettings(out vignette);
        loadOnce = true;
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        if (rem > 0f)
        {
            rem -= Time.fixedDeltaTime;
        }

        List<Bleed> newBleeds = new List<Bleed>();
        foreach (Bleed bleed in bleeds)
        {
            float rem = bleed.BleedUpdate(Time.fixedDeltaTime);
            if (rem > 0)
            {
                ChangeHealth(-rem);
                newBleeds.Add(bleed);
                //Debug.Log("krc health " + health);
            }
        }
        bleeds = newBleeds;

        ChangeHealth(0.025f * Time.fixedDeltaTime);
    }

    private void OnTriggerEnter(Collider other)
    {
        SharpObject hea = other.gameObject.GetComponent<SharpObject>();
        //Debug.Log(other.gameObject.name + "is fucking me");

        if (hea != null && hea.sharp)
        {
            //Debug.Log(other.gameObject.name + "is fucking me");
            float sharp = hea.CalcSharpness();
            if (sharp > 0.3f)
            {

                Bleed bleed = new Bleed();
                bleed.Init(0.1f * sharp, 3f);
                bleeds.Add(bleed);

                GameObject partsss = Instantiate(particles, this.transform);
                bleed.bleedParticles = partsss;

                Vector3 closePoint = other.ClosestPoint(transform.position);
                partsss.transform.position = closePoint;
                partsss.transform.LookAt(transform.position + other.transform.position - transform.position);

                //bleed.damage += 0.4f * sharp;
                //ChangeHealth(-0.4f * sharp);
            }
            Debug.Log(other.gameObject.name + "is fucking me and i only got " + health + " health :(");
        }
    }
    private void OnTriggerExit(Collider other)
    {
        SharpObject hea = other.gameObject.GetComponent<SharpObject>();

        if (hea != null)
        {
            //Debug.Log(other.gameObject.name + "is fucking me");
            float sharp = hea.CalcSharpness();
            if (sharp > 0.3f)
            {

                Bleed bleed = new Bleed();
                bleed.Init(0.2f * sharp, 3f);
                bleeds.Add(bleed);

                GameObject partsss = Instantiate(particles, this.transform);
                bleed.bleedParticles = partsss;

                Vector3 closePoint = other.ClosestPoint(transform.position);
                partsss.transform.position = closePoint;
                partsss.transform.LookAt(transform.position + other.transform.position - transform.position);

                //bleed.damage += 0.4f * sharp;
                //ChangeHealth(-0.4f * sharp);
            }
            //Debug.Log(other.gameObject.name + "is fucking me and i only got " + health + " health :(");
        }
    }

    private void OnTriggerStay(Collider other)
    {
        Ciggy cig = other.gameObject.GetComponent<Ciggy>();
        if (cig != null && rem <= 0f && cig.on)
        {
            rem = delay;
            Vector3 closePoint = other.ClosestPoint(transform.position);
            //other.transform.position = closePoint;
            //other.transform.LookAt(transform.position + other.transform.position - transform.position);
            EffectsMaster.instance.CreateParticleAt(1, closePoint);
        }

        Heatable heat = other.gameObject.GetComponent<Heatable>();

        if (heat != null)
        {
            //Debug.Log(other.gameObject.name + "is fucking me");
            float temp = heat.temperature;
            if (temp > 0.3f)
                ChangeHealth(-0.1f * Time.fixedDeltaTime * temp);
        }

        /*SharpObject hea = other.gameObject.GetComponent<SharpObject>();
        if (hea != null)
        {
            //Debug.Log(other.gameObject.name + "is fucking me");
            float sharp = hea.CalcSharpness();
            if (sharp > 0.3f)
            {

                Bleed bleed = new Bleed();
                bleed.Init(0.4f * sharp, 3f);
                bleeds.Add(bleed);

                GameObject partsss = Instantiate(particles, this.transform);
                bleed.bleedParticles = partsss;

                Vector3 closePoint = other.ClosestPoint(transform.position);
                partsss.transform.position = closePoint;
                partsss.transform.LookAt(transform.position + other.transform.position - transform.position);

                //bleed.damage += 0.4f * sharp;
                //ChangeHealth(-0.4f * sharp);
            }
            Debug.Log(other.gameObject.name + "is fucking me and i only got " + health + " health :(");
        }*/
    }

    void ChangeHealth(float dmg)
    {
        health += dmg;
        health = Mathf.Clamp(health, 0f, 1f);
        image.fillAmount = health;
        //vignette.intensity.value = (1f - health) * 0.5f;

        if (loadOnce && health < 0.001f)
        {
            GlobalVariables.StopTimer();
            loadOnce = false;
            SceneManager.LoadSceneAsync(2, LoadSceneMode.Single);
        }
    }

    public class Bleed
    {
        public float damage;
        public float timer = 3f;
        public GameObject bleedParticles;

        public void Init(float dmnmg, float tmer)
        { 
            damage = dmnmg / tmer;
            this.timer = tmer;
        }

        public float BleedUpdate(float diff)
        {
            timer -= diff;
            if (timer <= 0f)
            {
                diff = -1f;
                Destroy(bleedParticles);
            }
            return diff * damage;
        }
    }
}
