using UnityEngine;
using UnityEngine.SceneManagement;

[DefaultExecutionOrder(-100)]
public class Bootstrapper : MonoBehaviour
{
    // [SerializeField] private SceneLoadEvent _SceneLoadEvent;
    [SerializeField] private string scene;

    private void Awake()
    {
        if (!SceneManager.GetSceneByName(scene).isLoaded)
        {
            SceneManager.LoadScene(scene, LoadSceneMode.Additive);
            // _SceneLoadEvent.Invoke(new SceneLoadOptions { scene = scene });
        }
    }
}
