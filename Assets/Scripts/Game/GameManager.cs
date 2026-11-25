using System.Collections;
using System.Collections.Concurrent;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

public struct CurrentLevel
{
    public LevelData data;
    public LevelManager manager;
}

public class GameManager : MonoBehaviour
{
    [Header("Data")]
    [SerializeField] private GameState _GameState;
    [SerializeField] private ShipScreens _ShipScreens;
    [SerializeField] private ShipComponents _ShipComponents;
    [SerializeField] private LevelProgression _LevelProgression;

    [Header("Ship Screens")]
    [SerializeField] private ShipScreen navigationScreen;
    [SerializeField] private ShipScreen fuelScreen;
    [SerializeField] private ShipScreen temperatureScreen;
    [SerializeField] private ShipScreen oxygenScreen;
    [SerializeField] private ShipScreen menuScreen;

    [Header("Ship Components")]
    [SerializeField] private SteeringWheel steeringWheel;

    private CurrentLevel currentLevel = new() { data = null, manager = null };

    private void Awake()
    {
        InitializeShipData();
    }

    private void InitializeShipData()
    {
        _ShipScreens.navigationScreen = navigationScreen;
        _ShipScreens.fuelScreen = fuelScreen;
        _ShipScreens.temperatureScreen = temperatureScreen;
        _ShipScreens.oxygenScreen = oxygenScreen;
        _ShipScreens.menuScreen = menuScreen;
        _ShipComponents.steeringWheel = steeringWheel;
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
        currentLevel.manager.StartLevel();
    }

    public void OnLevelComplete()
    {
        Debug.Log("Hallo");
        StartCoroutine(LoadNextLevel());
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
    }
}
