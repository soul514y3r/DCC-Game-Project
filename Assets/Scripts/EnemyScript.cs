
using UnityEngine;

public class EnemyScript : MonoBehaviour
{
    
    public static EnemyScript Instance {get; set;}
    public EnemyObject enemyObject;


    Animator anim;
    void Awake()
    {
        Instance = this;
        anim = gameObject.GetComponent<Animator>();
    }

    public void Attack()
    {
        anim.SetTrigger("AttackDown");
        
    }
    public void DealDamage()
    {
        PlayerScript.Instance.TakeDamage(99999999);
    
    }

    public void TakeDamage(int Damage)
    {
        if(Damage > enemyObject.HP)
        {
            enemyObject.HP = 0;
            Defeated();
        }
        else
        {
            enemyObject.HP -= Damage;
        }
    
        
    }
    public void GetSmitten()
    {
        Defeated();
    }
    public void Defeated()
    {
        Debug.Log("You Won");
        SceneScript.instance.SwitchScene(1);
    }

}