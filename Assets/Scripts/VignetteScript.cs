using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

public class VignetteScript : MonoBehaviour
{
    public static VignetteScript Instance {get; set;}
    static readonly int MultID  = Shader.PropertyToID("_Mult");
    public Material Vignette;
    bool isPlaying;
    bool Ini;
    public float timeMult;
    public float max;
    public float min;

    void Awake()
    {
        Instance = this;
    }

    public void PulseOne()
    {
        StartCoroutine(Pulse());
    }

    public IEnumerator Pulse()
    {
        isPlaying = true;
        if(Ini != true)
        yield return StartCoroutine(PulseIn(max, timeMult));
        else
        yield return StartCoroutine(PulseOut(min, timeMult));
        isPlaying = false;
        
    }
    
    public IEnumerator PulseIn(float max, float TimeMult)
    {
        while(Vignette.GetFloat(MultID) < max)
        {
        Vignette.SetFloat(MultID, Vignette.GetFloat(MultID) + 0.001f);
        yield return new WaitForSeconds(TimeMult);
        }
        
        {
            Ini = true;
        }

        
        
    }

    public IEnumerator PulseOut(float min, float TimeMult)
    {
        while(Vignette.GetFloat(MultID) > min)
        {
        Vignette.SetFloat(MultID, Vignette.GetFloat(MultID) - 0.001f);
        yield return new WaitForSeconds(TimeMult);
        }
        

        {
            Ini = false;
        }
    }
}
