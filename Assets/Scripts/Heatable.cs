using System.Collections;
using System.Collections.Generic;
using UnityEditor.Rendering;
using UnityEngine;

public class Heatable : MonoBehaviour
{
    public bool changeColor = true;
    [Range(0.0f, 1.0f)]
    public float dissipates = 1f;
    [Range (0.0f, 1.0f)]
    public float temperature = 0.0f;
    public float strength = 1.0f;
    [Range(0.0f, 1.0f)]
    public float smoothness = 1f;
    [Range(0.0f, 1.0f)]
    public float sheend = 0f;

    public Material[] materials;
    public MetalType metal;
    public Color colour;

    Renderer render;
    MaterialPropertyBlock propertyBlock;

    // Start is called before the first frame update
    void Awake()
    {
        //propertyBlock = new MaterialPropertyBlock();
        render = GetComponent<MeshRenderer>();
        if (propertyBlock == null)
            propertyBlock = new MaterialPropertyBlock();
        //materials[(int)metal] = render.material;

        changeSmoothness(0f);
        changeColour();
        SetMetal(metal);
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        if (temperature > 0f)
            changeTemperature(-Time.fixedDeltaTime/20f * dissipates);

        if (sheend > 0f)
        {
            sheend -= Time.fixedDeltaTime;
            sheend = Mathf.Max(0f, sheend);
            SheenProc();
        }
    }

    public void SheenProc()
    {
        if (!changeColor)
            return;

        Debug.Log("SHEEEEESHHH");
        propertyBlock.SetFloat("_Sheen", sheend);
        render.SetPropertyBlock(propertyBlock);
    }

    public void changeTemperature(float input)
    {
        temperature += input;
        //temperature = Mathf.Min(1f, temperature);
        temperature = Mathf.Clamp01(temperature);

        changeColour();
    }

    public void changeColour()
    {
        if (!changeColor)
            return;

        //Debug.Log("thigns're heatin up");
        colour.r = temperature;
        colour.g = temperature / 2f;
        colour.a = 1f;

        propertyBlock.SetColor("_EmissionColor", colour * 1.5f);
        render.SetPropertyBlock(propertyBlock);
        materials[(int)metal].EnableKeyword("_EMISSION");
        //render.material.SetColor(Shader.PropertyToID("_EmissionColor"), colour * 3f);
        //this.GetComponent<Renderer>().material.color = colour;
    }
    public void changeSmoothness(float input)
    {
        if (!changeColor)
            return;

        float prevSmooth = smoothness;

        smoothness += input;
        smoothness = Mathf.Clamp01(smoothness);

        propertyBlock.SetFloat("_Smooth", smoothness);
        render.SetPropertyBlock(propertyBlock);

        if (prevSmooth != 1 && smoothness == 1)
        {
            sheend = 2f;
        }

        /*propertyBlock.SetFloat("_Smooth", smoothness);
        render.SetPropertyBlock(propertyBlock);*/
    }

    public void SetMetal(MetalType newtype)
    {
        if (!changeColor)
            return;

        metal = newtype;
        render.material = materials[(int)newtype];
    }
}

public enum MetalType{ iron,bronze,gold }
