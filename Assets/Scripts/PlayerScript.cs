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
        Instance = this;
        DontDestroyOnLoad(gameObject);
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
        SceneScript.instance.SwitchScene(1);
    }

    public void Heal(int heal)
    {
        if(heal >= MaxHP)
        playerObject.HP = MaxHP;
        else
        playerObject.HP += heal;
    }
}
