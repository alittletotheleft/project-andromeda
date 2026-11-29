using System.Collections;
using UnityEditorInternal;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    [Header("Data")]
    [SerializeField] private GameState _GameState;
    [SerializeField] private LevelProgression _LevelProgression;

    [Header("Sub-Managers")]
    [SerializeField] private ShipManager _ShipManager;
    [SerializeField] private LevelLoadManager _LevelLoadManager;

    [Space]
    [SerializeField] private TransitionEvent _TransitionFadeIn;
    [SerializeField] private TransitionEvent _TransitionFadeOut;
    [SerializeField] private VoidEvent _LevelStart;
    [SerializeField] private VoidEvent _GameComplete;
    [SerializeField] private SceneLoadEvent _SceneLoad;
    [SerializeField] private Canvas gameOverCanvas;
    [SerializeField] private SceneReference gameCore;
    [SerializeField] private SceneReference gameComplete;
    private bool isTransitioning;

    private void Awake()
    {
        _ShipManager.InitializeShipData();
        _GameState.Initialize();
        gameOverCanvas.gameObject.SetActive(false);
        isTransitioning = false;
    }

    private void Start()
    {
        EnsureCoreSceneActive();
        if (TryBindExistingLevel(out LevelManager manager))
        {
            BindAndStartLevel(manager);
            return;
        }

        StartCoroutine(TransitionToLevel(_LevelProgression.levels[0], false, false));
    }

    private bool TryBindExistingLevel(out LevelManager manager)
    {
        manager = FindAnyObjectByType<LevelManager>();
        return manager != null;
    }

    private void BindAndStartLevel(LevelManager manager)
    {
        _GameState.currentLevel = manager.GetData();
        _GameState.isGameRunning = true;
        _LevelStart.Invoke();
    }

    private void EnsureCoreSceneActive()
    {
        Scene coreScene = SceneManager.GetSceneByName(gameCore.SceneName);
        if (coreScene.IsValid() && SceneManager.GetActiveScene() != coreScene)
        {
            SceneManager.SetActiveScene(coreScene);
        }
    }

    private LevelData GetNextLevel()
    {
        int currentIndex = _LevelProgression.levels.IndexOf(_GameState.currentLevel);
        int nextIndex = (currentIndex + 1) % _LevelProgression.levels.Count;
        return _LevelProgression.levels[nextIndex];
    }

    private bool IsCurrentLevelLastLevel()
    {
        int currentIndex = _LevelProgression.levels.IndexOf(_GameState.currentLevel);
        return currentIndex + 1 >= _LevelProgression.levels.Count;
    }

    private IEnumerator TransitionToLevel(LevelData targetLevel, bool unloadCurrent, bool withFade)
    {
        isTransitioning = true;
        _GameState.isGameRunning = false;
        bool isFadeComplete;
        void FadeComplete() => isFadeComplete = true;

        if (withFade)
        {
            isFadeComplete = false;
            _TransitionFadeIn.Invoke(new TransitionEventOptions { callback = FadeComplete });
            yield return new WaitUntil(() => isFadeComplete);
        }

        EnsureCoreSceneActive();
        gameOverCanvas.gameObject.SetActive(false);

        if (unloadCurrent && _GameState.currentLevel != null)
        {
            yield return SceneManager.UnloadSceneAsync(_GameState.currentLevel.sceneName);
            _GameState.currentLevel = null;
        }

        yield return SceneManager.LoadSceneAsync(targetLevel.sceneName, LoadSceneMode.Additive);

        if (TryBindExistingLevel(out LevelManager loadedManager))
        {
            BindAndStartLevel(loadedManager);
        }
        else
        {
            Debug.LogError($"{name}: Loaded '{targetLevel.sceneName}', but no LevelManager was found.");
        }

        if (withFade)
        {
            isFadeComplete = false;
            _TransitionFadeOut.Invoke(new TransitionEventOptions { callback = FadeComplete });
            yield return new WaitUntil(() => isFadeComplete);
        }

        isTransitioning = false;
    }

    public void OnLevelComplete()
    {
        if (isTransitioning) return;
        _ShipManager.ClearAllScreens();
        if (IsCurrentLevelLastLevel())
        {
            // _GameComplete.Invoke();
            // _SceneLoad.Invoke(new SceneLoadEventOptions { sceneReference = gameComplete });
            OnGameComplete();
            return;
        }

        LevelData nextLevel = GetNextLevel();
        StartCoroutine(TransitionToLevel(nextLevel, true, false));
    }

    public void OnGameOver()
    {
        _GameState.isGameRunning = false;
        gameOverCanvas.gameObject.SetActive(true);
    }

    public void OnGameRestart()
    {
        StartCoroutine(TransitionToLevel(_GameState.currentLevel, true, true));
    }

    public void OnGameComplete()
    {
        _SceneLoad.Invoke(new SceneLoadEventOptions { sceneReference = gameComplete });
    }
}
