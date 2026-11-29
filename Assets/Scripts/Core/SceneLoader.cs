using System.Collections;
using System.Collections.Generic;
using System.Runtime.Serialization.Formatters;
using UnityEditor.Rendering.Universal.ShaderGraph;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneLoader : MonoBehaviour
{
    [SerializeField] private TransitionEvent _TransitionFadeIn;
    [SerializeField] private TransitionEvent _TransitionFadeOut;
    [SerializeField] private SceneReference coreScene;
    [SerializeField] private SceneReference defaultScene;
    private bool isLoading;

    private void Awake()
    {
        isLoading = false;
    }

    private void Start()
    {
        if (SceneManager.sceneCount == 1)
        {
            StartCoroutine(LoadNewScene(new SceneLoadEventOptions { sceneReference = defaultScene }, false));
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

    private IEnumerator LoadNewScene(SceneLoadEventOptions options, bool withFadeIn = true)
    {
        isLoading = true;
        bool isTransitionComplete;
        void TransitionComplete() => isTransitionComplete = true;

        // Fade in
        if (withFadeIn)
        {
            Debug.Log($"{name}: Attempting fade in...");
            isTransitionComplete = false;
            _TransitionFadeIn.Invoke(new TransitionEventOptions { callback = TransitionComplete });
            yield return new WaitUntil(() => isTransitionComplete);
            Debug.Log($"{name}: Fade in complete.");
        }

        EnsureCoreActiveScene();
        Debug.Log($"{name}: Unloading all scenes...");
        yield return StartCoroutine(UnloadAllScenes());
        Debug.Log($"{name}: Loading new scene \"options.sceneReference.SceneName\"...");
        yield return SceneManager.LoadSceneAsync(options.sceneReference.SceneName, LoadSceneMode.Additive);

        // Fade out
        Debug.Log($"{name}: Attempting fade out...");
        isTransitionComplete = false;
        _TransitionFadeOut.Invoke(new TransitionEventOptions { callback = TransitionComplete });
        yield return new WaitUntil(() => isTransitionComplete);
        Debug.Log($"{name}: Fade out complete.");

        isLoading = false;
    }

    public void OnSceneLoad(SceneLoadEventOptions options)
    {
        if (isLoading) return;
        StartCoroutine(LoadNewScene(options));
    }
}
