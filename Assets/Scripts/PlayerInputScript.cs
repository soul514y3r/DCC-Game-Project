using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

public class PlayerInputScript : MonoBehaviour
{
   public static PlayerInputScript instance {get; set;}
   public VisualElement First;
   public VisualElement Secret;
   public List<VisualElement> elements = new List<VisualElement>();


   InputAction SecretSwitchAction;


    void Awake()
    {

        instance = this;
        SecretSwitchAction = InputSystem.actions.FindAction("SecretSwitch");

    }
    void OnEnable()
    {
        SecretSwitchAction.performed += SecretFocus;
    }
    void OnDisable()
    {
        SecretSwitchAction.performed -= SecretFocus; 
    }

    public void Focus(VisualElement element)
    {
        element.Focus();
    }

    void SecretFocus(InputAction.CallbackContext context)
    {
        if(Secret.focusController.focusedElement != Secret)
        {
            Secret.Focus();
            Debug.Log(Secret.name);
        }
        else
        {
            First.Focus();
            Debug.Log(First.name);
        }
        
    }

}
