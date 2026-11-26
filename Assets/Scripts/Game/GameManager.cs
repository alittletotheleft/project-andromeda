using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    [Header("Data")]
    [SerializeField] private GameState _GameState;
    [SerializeField] private ShipScreens _ShipScreens;
    [SerializeField] private ShipComponents _ShipComponents;
    [SerializeField] private LevelProgression _LevelProgression;

    [Header("Sub-Managers")]
    [SerializeField] private ShipManager _ShipManager;
    [SerializeField] private LevelLoadManager _LevelLoadManager;

    [Space]
    [SerializeField] private Canvas gameOverCanvas;

    private CurrentLevel currentLevel = new() { data = null, manager = null };

    private void Awake()
    {
        _ShipManager.InitializeShipData();
        _GameState.Initialize();
        
        gameOverCanvas.gameObject.SetActive(false);
    }

    private void Start()
    {
        StartCoroutine(InitializeLevel());
    }

    private IEnumerator InitializeLevel()
    {
        // If a level isn't loaded, initialize Level 1 by default
        GameObject currentLevelManagerGO = GameObject.FindGameObjectWithTag("LevelManager");
        if (currentLevelManagerGO == null)
        {
            AsyncOperation asyncLoad = SceneManager.LoadSceneAsync(_LevelProgression.levels[0].sceneName, LoadSceneMode.Additive);
            while (!asyncLoad.isDone) { yield return null; }
            Debug.Log($"{name}: Loaded level \"{_LevelProgression.levels[0].sceneName}\"");
        }
        if (SceneManager.GetActiveScene().name != "GameCore")
        {
            SceneManager.SetActiveScene(SceneManager.GetSceneByName("GameCore"));
        }

        GetCurrentLevel();
        StartLevel();
    }

    private void GetCurrentLevel()
    {
        GameObject currentLevelManagerGO = GameObject.FindGameObjectWithTag("LevelManager");
        currentLevel.manager = currentLevelManagerGO.GetComponent<LevelManager>();
        currentLevel.data = currentLevel.manager.GetData();
        if (currentLevel.manager == null)
        {
            Debug.LogError($"{name} [ERROR]: Could not find the current level's Manager.");
        }
    }

    private void StartLevel()
    {
        _GameState.isGameRunning = true;
        currentLevel.manager.StartLevel();
    }

    private IEnumerator LoadNextLevel()
    {
        // Ensure that GameCore is the active scene
        if (SceneManager.GetActiveScene().name != "GameCore")
        {
            SceneManager.SetActiveScene(SceneManager.GetSceneByName("GameCore"));
        }

        // Unload current level
        AsyncOperation asyncUnload = SceneManager.UnloadSceneAsync(currentLevel.data.sceneName);
        while (!asyncUnload.isDone) { yield return null; }

        // Load next level
        int nextIndex = _LevelProgression.levels.IndexOf(currentLevel.data)+1;
        if (nextIndex >= _LevelProgression.levels.Count)
        {
            nextIndex = 0;
        }
        Debug.Log($"{name}: Attempting to load scene \"{_LevelProgression.levels[nextIndex].sceneName}\"");
        AsyncOperation asyncLoad = SceneManager.LoadSceneAsync(_LevelProgression.levels[nextIndex].sceneName, LoadSceneMode.Additive);
        while (!asyncLoad.isDone) { yield return null; }

        GetCurrentLevel();
        StartLevel();
    }

    private IEnumerator ReloadCurrentLevel()
    {
        // Ensure that GameCore is the active scene
        if (SceneManager.GetActiveScene().name != "GameCore")
        {
            SceneManager.SetActiveScene(SceneManager.GetSceneByName("GameCore"));
        }

        // Unload current level
        AsyncOperation asyncUnload = SceneManager.UnloadSceneAsync(currentLevel.data.sceneName);
        while (!asyncUnload.isDone) { yield return null; }

        // Reload current level
        Debug.Log($"{name}: Attempting to load scene \"{currentLevel.data.sceneName}\"");
        AsyncOperation asyncLoad = SceneManager.LoadSceneAsync(currentLevel.data.sceneName, LoadSceneMode.Additive);
        while (!asyncLoad.isDone) { yield return null; }

        GetCurrentLevel();
        StartLevel();
    }

    public void OnLevelComplete()
    {
        _ShipManager.ClearAllScreens();
        StartCoroutine(LoadNextLevel());
    }

    public void OnGameOver()
    {
        _GameState.isGameRunning = false;
        gameOverCanvas.gameObject.SetActive(true);
    }

    public void OnGameRestart()
    {
        StartCoroutine(ReloadCurrentLevel());
        gameOverCanvas.gameObject.SetActive(false);
    }
}
