using UnityEngine;

public class PlayerScript : MonoBehaviour
{
    public static PlayerScript Instance { get; set;}
    public bool HasSecretKey;
    public bool IsEmpowered;

    void Awake()
    {
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }
}
