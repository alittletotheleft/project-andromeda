using System.Collections;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    [Header("Data")]
    [SerializeField] private GameState _GameState;
    [SerializeField] private ShipScreens _ShipScreens;
    [SerializeField] private ShipComponents _ShipComponents;
    [SerializeField] private string defaultLevel = "Level1";

    [Header("Ship Screens")]
    [SerializeField] private ShipScreen navigationScreen;
    [SerializeField] private ShipScreen fuelScreen;
    [SerializeField] private ShipScreen temperatureScreen;
    [SerializeField] private ShipScreen oxygenScreen;
    [SerializeField] private ShipScreen menuScreen;

    [Header("Ship Components")]
    [SerializeField] private SteeringWheel steeringWheel;

    private LevelManager currentLevelManager = null;
 
    private void Awake()
    {
        InitializeShipData();
    }

    private void InitializeShipData()
    {
        _ShipScreens.navigationScreen   = navigationScreen;
        _ShipScreens.fuelScreen         = fuelScreen;
        _ShipScreens.temperatureScreen  = temperatureScreen;
        _ShipScreens.oxygenScreen       = oxygenScreen;
        _ShipScreens.menuScreen         = menuScreen;
        _ShipComponents.steeringWheel   = steeringWheel;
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
            AsyncOperation asyncLoad = SceneManager.LoadSceneAsync(defaultLevel, LoadSceneMode.Additive);
            while (!asyncLoad.isDone) { yield return null; }
            Debug.Log($"{name}: Loaded level \"{defaultLevel}\"");
        
        }
        if (SceneManager.GetActiveScene().name != "GameCore")
        {
            SceneManager.SetActiveScene(SceneManager.GetSceneByName("GameCore"));
        }

        currentLevelManagerGO = GameObject.FindGameObjectWithTag("LevelManager");
        currentLevelManager = currentLevelManagerGO.GetComponent<LevelManager>();
        if (currentLevelManager == null)
        {
            Debug.LogError($"{name} [ERROR]: Could not find the current level's Manager.");
        }

        StartLevel();
    }

    private void StartLevel()
    {
        Debug.Log($"{currentLevelManager}");
        currentLevelManager.StartLevel();
    }

    private IEnumerator CompleteLevel()
    {
        // yield return await currentLevelManager.EndLevel();
        SceneManager.LoadScene(currentLevelManager.GetNextLevel(), LoadSceneMode.Additive);
        yield return SceneManager.UnloadSceneAsync(currentLevelManager.GetLevel());
    }
}
