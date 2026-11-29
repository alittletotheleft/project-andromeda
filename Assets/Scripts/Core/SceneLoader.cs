using System.Collections;
using System.Collections.Generic;
using System.Runtime.Serialization.Formatters;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneLoader : MonoBehaviour
{
    [SerializeField] private SceneReference coreScene;
    [SerializeField] private SceneReference defaultScene;
    private bool isLoading;

    private void Awake()
    {
        isLoading = false;
        if (SceneManager.sceneCount == 1)
        {
            StartCoroutine(LoadNewScene(new SceneLoadEventOptions { sceneReference = defaultScene }));
        }
    }

    private void EnsureCoreActiveScene()
    {
        Scene core = SceneManager.GetSceneByName(coreScene.SceneName);
        if (SceneManager.GetActiveScene() != core)
        {
            SceneManager.SetActiveScene(core);
        }
    }

    private IEnumerator UnloadAllScenes()
    {
        Scene core = SceneManager.GetSceneByName(coreScene.SceneName);
        for (int i = SceneManager.sceneCount - 1; i >= 0; i--)
        {
            Scene scene = SceneManager.GetSceneAt(i);
            if (!scene.IsValid() || scene == core)
            {
                continue;
            }
            yield return SceneManager.UnloadSceneAsync(scene);
        }
    }

    private IEnumerator LoadNewScene(SceneLoadEventOptions options)
    {
        isLoading = true;
        EnsureCoreActiveScene();
        yield return StartCoroutine(UnloadAllScenes());
        yield return SceneManager.LoadSceneAsync(options.sceneReference.SceneName, LoadSceneMode.Additive);
        isLoading = false;
    }

    public void OnSceneLoad(SceneLoadEventOptions options)
    {
        if (isLoading) return;
        StartCoroutine(LoadNewScene(options));
    }
}
