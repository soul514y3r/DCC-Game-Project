using System.Collections;
using UnityEngine;


public class PlayerScript : MonoBehaviour
{
    public static PlayerScript Instance { get; set;}
    public bool HasSecretKey;
    public bool IsEmpowered;
    public PlayerObject playerObject;
    [SerializeField] int MaxHP;

    void Awake()
    {
        if(Instance == null)
        {
            Instance = this;
        DontDestroyOnLoad(gameObject);
        }
        else
        {
            DestroyImmediate(gameObject);
            PlayerScript.Instance.Heal(999);
            Debug.Log("A duplicate soul has invigorated you");
        }
        
    }

    public void TakeDamage(int Damage)
    {
        if(Damage >= playerObject.HP)
        {
            playerObject.HP = 0;
            Dead();
        }
        else
        {
            playerObject.HP -= Damage;
            
        }
        HitStopScript.instance.StartHitstop(0.3f, 0.6f);
    
        
    }
    public void DealDamage()
    {
        EnemyScript.Instance.TakeDamage(10);
        
    }
    public void Smite()
    {
        EnemyScript.Instance.GetSmitten();
    }
    public void Dead()
    {
        Debug.Log("You Dieded");
        StartCoroutine(Die());
        
    }
    IEnumerator Die()
    {
        yield return VignetteScript.Instance.PulseIn(1.5f, 0.0001f);
        yield return SceneScript.instance.Switching(0);
        VignetteScript.Instance.Vignette.SetFloat("_Mult", 0.3f);
    }

    public void Heal(int heal)
    {
        if(heal >= MaxHP)
        playerObject.HP = MaxHP;
        else
        playerObject.HP += heal;
    }
}
