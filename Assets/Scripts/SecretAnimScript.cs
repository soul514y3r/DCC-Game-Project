using UnityEngine;
using UnityEngine.UIElements;

public class SecretAnimScript : MonoBehaviour
{
    PanelRenderer renderer;
    Button secretBut;
    public Sprite sprite;
    Animator anim;
    Sprite lastSprite;

    void Awake()
    {
        anim = gameObject.GetComponent<Animator>();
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
        secretBut = Root.Q<Button>("SecretBut");
        secretBut.clicked += SecretScript.Instance.KeyInserted;

        PlayerInputScript.instance.Secret = secretBut;
    }

    void Update()
    {
        if(PlayerScript.Instance.HasSecretKey)
        {
            secretBut.style.display = DisplayStyle.Flex;
        if(PlayerScript.Instance.IsEmpowered)
        anim.SetBool("IsUnlocked", true);

        if(sprite != lastSprite)
        {
        secretBut.style.backgroundImage = new StyleBackground(sprite);
        lastSprite = sprite;
        } 
        }
        else
        {
            secretBut.style.display = DisplayStyle.None;
        }
        
    }
}

