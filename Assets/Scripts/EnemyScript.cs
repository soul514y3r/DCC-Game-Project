
using System.Collections;
using UnityEngine;

public class EnemyScript : MonoBehaviour
{
    
    public static EnemyScript Instance {get; set;}
    public EnemyObject enemyObject;
    [SerializeField] int MaxHP;


    Animator anim;
    void Awake()
    {
        Instance = this;
        anim = gameObject.GetComponent<Animator>();
        enemyObject.HP = MaxHP;
    }

    public void Attack()
    {
        anim.SetTrigger("AttackDown");
        
    }
    public void DealDamage(int damage)
    {
        PlayerScript.Instance.TakeDamage(damage);
    
    }

    public void TakeDamage(int Damage)
    {
        if(Damage >= enemyObject.HP)
        {
            enemyObject.HP = 0;
            Defeated();
        }
        else
        {
            enemyObject.HP -= Damage;
        }
        HitStopScript.instance.StartHitstop(0.3f, 0.6f);
    
        
    }
    public void GetSmitten()
    {
        enemyObject.HP = 0;
        Defeated();
    }
    public void Defeated()
    {
        Debug.Log("You Won");
        StartCoroutine(Die());
        
    }

    IEnumerator Die()
    {
        anim.SetBool("isDead", true);
        yield return new WaitForSeconds(3);
        SceneScript.instance.SwitchScene(0);
    }
    public void Shake()
    {
        ScreenshakeScript.instance.shakeScreen(0.3f, 2,0.01f);
    }

}