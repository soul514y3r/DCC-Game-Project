using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneScript : MonoBehaviour
{
    public static SceneScript instance {get; set;}

    void Awake()
    {
        instance = this;
    }
    public void SwitchScene(int sceneindx)
    {
        SceneManager.LoadScene(sceneindx,LoadSceneMode.Single);
    }
    public void Exit()
    {
        Application.Quit();
        #if UNITY_EDITOR
        Debug.LogError("Application.Quit does nothing in the editor!");
        #endif
    }
}
