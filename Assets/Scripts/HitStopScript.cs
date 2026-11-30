using System.Collections;
using UnityEngine;

public class HitStopScript : MonoBehaviour
{
    public static HitStopScript instance {get; set;}

    void Awake()
    {
        instance = this;
    }

    public void StartHitstop(float strength, float duration)
    {
        StartCoroutine(Hitstop(strength, duration));
    }

    IEnumerator Hitstop(float strength, float duration)
    {
        Time.timeScale = strength;
        yield return new WaitForSecondsRealtime(duration);
        Time.timeScale = 1;
    }
}
