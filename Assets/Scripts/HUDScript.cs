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
        buttons = Root.Query<ActionButton>().ToList();
        foreach(ActionButton b in buttons)
        {
            if(b.Kind == ButtonKind.Consumable)
            b.clicked += () => Consume(b.name);
            
            else if (b.Kind == ButtonKind.Attack)
            b.clicked += () => Attack(b.name);
            
            
        }
    }

    void Consume(string Item)
    {
        Debug.Log("You consumed " + Item);
    }

    void Attack(string Action)
    {
        Debug.Log("You Did a " + Action + " Against the enemy");
    }

}
