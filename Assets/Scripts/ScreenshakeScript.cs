using System.Collections;
using UnityEngine;
using UnityEngine.UIElements;

public class ScreenshakeScript : MonoBehaviour
{
    public static ScreenshakeScript instance {get; set;}
    Transform mainCam;
    Vector3 OGPos;
    float randomX;
    float randomY;
    public VisualElement root;
    void Awake()
    {
        instance = this;
        mainCam = Camera.main.gameObject.transform;
        OGPos = mainCam.position;
    }
    public void defaultshake()
    {
        shakeScreen(1, 1, 0.01f);
    }
    public void shakeScreen(float duration, float strength, float jump)
    {
        StartCoroutine(Shake(duration, strength, jump));
    }

    IEnumerator Shake(float duration, float strength, float jump)
    {
        
        for(float i = 0; i < duration; i += jump)
        {
        randomX = Random.Range(-strength, strength);
        randomY = Random.Range(-strength, strength);
        Vector2 rando = new Vector2(randomX, randomY);
        //mainCam.position = new Vector3(mainCam.position.x + randomX, mainCam.position.y + randomY, -10);
        if(root != null)root.style.translate = new Translate(randomX*10, randomY*10);
        yield return new WaitForSeconds(jump);
        //mainCam.position = OGPos;
        }
        

        
    }
}
