using UnityEngine;

public class MusicPlayerScript : MonoBehaviour
{
    public static MusicPlayerScript Instance {get; set;}
    public AudioSource source;

    void Awake()
    {
        Instance = this;
    }

    public void Play()
    {
        source.Play();
    }
    public void Stop()
    {
        source.Stop();
    }
}
