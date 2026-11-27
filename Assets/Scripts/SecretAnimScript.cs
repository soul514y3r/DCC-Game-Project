using UnityEngine;
using UnityEngine.UIElements;

public class SecretAnimScript : MonoBehaviour
{
    PanelRenderer renderer;
    Button secretBut;
    public Sprite sprite;

    Sprite lastSprite;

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
        secretBut = Root.Q<Button>("SecretBut");
        secretBut.clicked += SecretScript.Instance.KeyInserted;

        
    }

    void Update()
    {
        if(sprite != lastSprite)
        {
        secretBut.style.backgroundImage = new StyleBackground(sprite);
        lastSprite = sprite;
        }
    }
}

