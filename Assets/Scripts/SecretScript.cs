using UnityEngine;

public class SecretScript : MonoBehaviour
{
    public static SecretScript Instance {get; set;}

    void Awake()
    {
        DontDestroyOnLoad(gameObject);
        Instance = this;
    }

    public void KeyInserted()
    {
        if(PlayerScript.Instance.HasSecretKey)
        {
            PlayerScript.Instance.IsEmpowered = true;
        }
        else
        Debug.Log("No key");
    }
}
