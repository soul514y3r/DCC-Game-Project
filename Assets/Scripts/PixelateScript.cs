using System.Collections;
using UnityEngine;

public class PixelateScript : MonoBehaviour
{
    public static PixelateScript instance {get; set;}
    public Material Pixelate;
    static readonly int PixID   = Shader.PropertyToID("_Div");
    void Awake()
    {
        instance = this;
        Pixelate.SetFloat(PixID, 1920);
        
    }
    public void Pulse(float time)
    {
        StartCoroutine(PixelIn(time));
    }

    IEnumerator PixelIn(float duration)
    {
    float elapsed = 0;

    while (elapsed < duration)
    {
        elapsed += Time.deltaTime;
        float time = Mathf.Clamp01(elapsed / duration);
        
        float div = Mathf.Lerp(20f, Screen.height, Mathf.Pow(time, 3));
        Pixelate.SetFloat(PixID, div);
        yield return null;
    }
    Pixelate.SetFloat(PixID, Screen.height);
    }
}
