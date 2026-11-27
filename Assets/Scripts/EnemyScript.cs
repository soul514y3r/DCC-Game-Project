using UnityEngine;

public class EnemyScript : MonoBehaviour
{
    public static EnemyScript Instance {get; set;}
    Animator anim;
    void Awake()
    {
        Instance = this;
        anim = gameObject.GetComponent<Animator>();
    }

    public void Attack()
    {
        anim.SetTrigger(1);
    }
}
