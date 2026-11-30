using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UIElements;

public class MainMenuScript : MonoBehaviour
{
    PanelRenderer renderer;
    Button ContinueBut;
    Button EndBut;

    public UnityEvent ContinueEvent;
    public UnityEvent EndEvent;
    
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
        ContinueBut = Root.Q<Button>("ContinueBut");
        
        if (ContinueBut == null)
        Debug.LogError("Didn't continue");
        else
        {
            Debug.Log($"Did " + ContinueBut.name);
            ContinueBut.clicked += ContinueEvent.Invoke;
        }
        
        EndBut = Root.Q<Button>("EndBut");
        if (EndBut == null)
        Debug.LogWarning("Didn't End");
        else
        {
            Debug.Log($"Did " + EndBut.name);
            EndBut.clicked += EndEvent.Invoke;
        }
        PlayerInputScript.instance.First = ContinueBut;

        //PlayerInputScript.instance.Focus(ContinueBut);
        StartCoroutine(fuckingFocus(ContinueBut));

    }

    IEnumerator fuckingFocus(VisualElement element)
    {
        yield return new WaitForSecondsRealtime(1);
        PlayerInputScript.instance.Focus(element);
    }




}
