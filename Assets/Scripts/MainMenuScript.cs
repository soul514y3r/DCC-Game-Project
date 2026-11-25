using System.Collections.Generic;
using Mono.Cecil.Cil;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UIElements;

public class MainMenuScript : MonoBehaviour
{
    PanelRenderer renderer;
    Button ContinueBut;
    Button EndBut;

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
        ContinueBut = Root.Q<Button>("ContinueBut");
        if (ContinueBut == null)
        Debug.LogError("Didn't continue");
        else
        {
            Debug.Log($"Did " + ContinueBut.name);
        }
        
        EndBut = Root.Q<Button>("EndBut");
        if (EndBut == null)
        Debug.LogError("Didn't End");
        else
        {
            Debug.Log($"Did " + EndBut.name);
        }
        

    }


    void Update()
    {
        
    }
}
