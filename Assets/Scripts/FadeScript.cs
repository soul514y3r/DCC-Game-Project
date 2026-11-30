using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FadeScript : MonoBehaviour
{
    public static FadeScript instance {get; set;}
    public float Intensity;
    public float Mult;
    public float Pow;

    public List<Material> materials = new List<Material>();

    static readonly int FadeID    = Shader.PropertyToID("_Intensity");
    bool isFading;

    void Awake()
    {
        instance = this;
    }





    public void StartFadeIn()
    {
       StartCoroutine(FadeIn(0));
    }
    public void StartFadeOut()
    {
        StartCoroutine(FadeOut(0));
    }

    public IEnumerator FadeIn(float seconds)
    {
        
        for(float i = 0; i <= 10; i += Mathf.Pow(Mult,Pow)*0.001f)
        {
            if(Intensity + Mathf.Pow(Mult,Pow)*0.001f <= 10)
        {
            Intensity += Mathf.Pow(Mult,Pow)*0.001f;
        }
        else if(Intensity < 10)
            {
                Intensity = 10;
            }
        foreach(Material m in materials)
        {
            m.SetFloat(FadeID, Intensity/10);
        }
        yield return new WaitForSeconds(0.001f);
        }
        yield return new WaitForSeconds(seconds);
    }

    public IEnumerator FadeOut(float seconds)
    {
        
        for(float i = 10; i >= 0; i -= Mathf.Pow(Mult,Pow)*0.001f)
        {
            if(Intensity - Mathf.Pow(Mult,Pow)*0.001f >= 0)
        {
            Intensity -= Mathf.Pow(Mult,Pow)*0.001f;
        }
        else if(Intensity > 0)
            {
                Intensity = 0;
            }
        foreach(Material m in materials)
        {
            m.SetFloat(FadeID, Intensity/10);
        }
        yield return new WaitForSeconds(0.001f);
        }
        yield return new WaitForSeconds(seconds);
    }
}
