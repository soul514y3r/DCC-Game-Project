using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class SecretScript : MonoBehaviour
{
    public static SecretScript Instance {get; set;}
    InputAction NavigateAction;
    InputAction BAction;
    InputAction AAction;
    Vector2 NavVec;
    int InputIndx;
    bool Adown;
    bool Bdown;

    void Awake()
    {
        DontDestroyOnLoad(gameObject);
        Instance = this;
        NavigateAction = InputSystem.actions.FindAction("Navigate");
        AAction = InputSystem.actions.FindAction("A");
        BAction = InputSystem.actions.FindAction("B");
        
    }
    void OnEnable()
    {
       NavigateAction.performed += NavigateInp;
        BAction.performed += BB;
        AAction.performed += AA; 
    }

    void OnDisable()
    {
        NavigateAction.performed -= NavigateInp;
        BAction.performed -= BB;
        AAction.performed -= AA;
    }

    void NavigateInp(InputAction.CallbackContext context)
    {
        if(context.control.device is Keyboard)
        {
            if(InputIndx < 8)
            {
                if(NavigateAction.WasPressedThisFrame())
                {
                NavVec = context.ReadValue<Vector2>();
                Unlock(CheckInp()); 
                }
            }
            else return;
        }
        else if(NavigateAction.WasPressedThisFrame())
        {
        NavVec = context.ReadValue<Vector2>();
        Unlock(CheckInp());
        }
        
    }
    void AA(InputAction.CallbackContext context)
    {
        if(context.control.device is Keyboard)
        {
           if(InputIndx > 8)
            {
                if(AAction.WasPressedThisFrame())
                {
                Adown = true;
                Unlock(CheckInp()); 
                }
            }
            else return;
        }
        else if(AAction.WasPressedThisFrame())
        {
        Adown = true;
        Unlock(CheckInp()); 
        }
        
    }
    void BB(InputAction.CallbackContext context)
    {
        if(BAction.WasPressedThisFrame())
        {
        Bdown = true;
        Unlock(CheckInp());  
        }
        
    }
    
    bool CheckInp()
    {
        bool inputbool = false;
        if(InputIndx < 2)
        {
            if(NavVec.y > 0.2f) inputbool = true;
            else
            {
              inputbool = false;
            InputIndx = 0;  
            }
        }
        else if(InputIndx > 1 && InputIndx < 4)
        {
            if(NavVec.y < -0.2f) inputbool = true;
            else
            {
              inputbool = false;
            InputIndx = 0;  
            }
        }
        else if(InputIndx == 4 || InputIndx == 6)
        {
            if(NavVec.x < -0.2f) inputbool = true;
            else
            {
              inputbool = false;
            InputIndx = 0;  
            }
        }
        else if(InputIndx == 5 || InputIndx == 7)
        {
            if(NavVec.x > 0.2f) inputbool = true; 
            else
            {
              inputbool = false;
            InputIndx = 0;  
            }
        }
        else if(InputIndx == 8)
        {
            if(Bdown == true) inputbool = true;
            else
            {
              inputbool = false;
            InputIndx = 0;  
            }
        }
        else if(InputIndx == 9)
        {
            if(Adown == true) inputbool = true;
            else
            {
              inputbool = false;
            InputIndx = 0;  
            }
        }
        else
        {
            inputbool = false;
            InputIndx = 0;
        }
        return inputbool;
    }
    void Unlock(bool check)
    {
        if(check == true)
        {
            InputIndx += 1;
        }

        if(InputIndx < 10)
        {
            
        }
        else if(InputIndx == 10)
        {
            PlayerScript.Instance.HasSecretKey = true;
            PixelateScript.instance.Pulse(1);
            InputIndx = 0;
        }


        Debug.Log(InputIndx);
    }
    

    public void KeyInserted()
    {
        if(PlayerScript.Instance.HasSecretKey)
        {
            PlayerScript.Instance.IsEmpowered = true;
        }
        else
        Debug.Log("No key");
    }
    void LateUpdate()
    {
        if(AAction.WasPressedThisFrame() != true)
        Adown = false;

        if(BAction.WasPressedThisFrame() != true)
        Bdown = false;
    }
}
