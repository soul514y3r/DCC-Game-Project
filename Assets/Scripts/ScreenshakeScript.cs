using System.Collections;
using UnityEngine;

public class ScreenshakeScript : MonoBehaviour
{
    Transform mainCam;
    Vector2 OGPos;
    float randomX;
    float randomY;
    void Awake()
    {
        mainCam = Camera.main.gameObject.transform;
        OGPos = mainCam.position;
    }
    void shakeScreen(float duration, float strength)
    {
        StartCoroutine(Shake(duration, strength));
    }

    IEnumerator Shake(float duration, float strength)
    {
        for(float i = 0; i < duration; i += strength)
        {
        randomX = Random.Range(-10, 10);
        randomY = Random.Range(-10, 10);
        Vector2 rando = new Vector2(randomX, randomY);
        mainCam.position = new Vector2(mainCam.position.x + randomX, mainCam.position.y + randomY);
        yield return new WaitForSeconds(strength);
        }
        
    }
}
