using UnityEngine;
using UnityEngine.SceneManagement;

[DefaultExecutionOrder(-100)]
public class Bootstrapper : MonoBehaviour
{
    [SerializeField] private SceneChangeEvent _SceneChangeEvent;
    [SerializeField] private string scene;

    private void Awake()
    {
        if (!SceneManager.GetSceneByName(scene).isLoaded)
        {
            SceneManager.LoadScene(scene, LoadSceneMode.Additive);
            // _SceneChangeEvent.Invoke(new SceneChangeOptions { scene = scene });
        }
    }
}
