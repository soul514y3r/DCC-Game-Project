using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

public class SceneScript : MonoBehaviour
{
    public static SceneScript instance {get; set;}

    void Awake()
    {
        instance = this;
        StartCoroutine(FadeOut());
        
    }
    void OnDestroy()
    {
        instance = null;
    }

    public void SwitchScene(int sceneindx)
    {
        StartCoroutine(Switching(sceneindx));
    
    }
    
    public IEnumerator Switching(int sceneindx)
    {
        
        yield return StartCoroutine(FadeScript.instance.FadeIn(1));
        SceneManager.LoadScene(sceneindx,LoadSceneMode.Single);
        
    }
    IEnumerator FadeOut()
    {
        yield return StartCoroutine(FadeScript.instance.FadeOut(0));
    }
    public void Exit()
    {
        Application.Quit();
        #if UNITY_EDITOR
        Debug.LogError("Application.Quit does nothing in the editor!");
        #endif
    }
}
