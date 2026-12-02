using System.Collections.Generic;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UIElements;

public class HUDScript : MonoBehaviour
{
    PanelRenderer renderer;
    List<ActionButton> buttons = new List<ActionButton>();
    public List<UnityEvent> events = new List<UnityEvent>();
   void Awake()
    {
        
        renderer = gameObject.GetComponent<PanelRenderer>();
    }

    void OnEnable()
    {
        renderer.RegisterUIReloadCallback(OnUI);
    }
    void OnDisable()
    {
        renderer.UnregisterUIReloadCallback(OnUI);
    }

    void OnUI(PanelRenderer renderer, VisualElement Root)
    {
        ScreenshakeScript.instance.root = Root;
        buttons = Root.Query<ActionButton>().ToList();
        foreach(ActionButton b in buttons)
        {
            if(b.Kind == ButtonKind.Consumable)
            b.clicked += () => Consume(b.name);
            
            else if (b.Kind == ButtonKind.Attack)
            b.clicked += () => Attack(b.name);
            
            
        }
        Root.dataSource = EnemyScript.Instance;

        ActionButton punchBut = Root.Q<ActionButton>("Punch");

        PlayerInputScript.instance.First = punchBut;

        PlayerInputScript.instance.Focus(punchBut);
    }

    void Consume(string Item)
    {
        Debug.Log("You consumed " + Item);
        PlayerScript.Instance.Heal(10);
        EnemyScript.Instance.Attack();
    }

    void Attack(string Action)
    {
        Debug.Log("You Did a " + Action + " Against the enemy");
        if(PlayerScript.Instance.IsEmpowered)
        PlayerScript.Instance.Smite();
        else
        {
        PlayerScript.Instance.DealDamage();
        EnemyScript.Instance.Attack();
        }
        
    }

}
