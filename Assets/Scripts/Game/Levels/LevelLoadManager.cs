using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelLoadManager : MonoBehaviour
{
    // public IEnumerator Test()
    // {
    //     yield return null;
    // }

    // private IEnumerator InitializeLevel()
    // {
    //     // If a level isn't loaded, initialize Level 1 by default
    //     GameObject currentLevelManagerGO = GameObject.FindGameObjectWithTag("LevelManager");
    //     if (currentLevelManagerGO == null)
    //     {
    //         AsyncOperation asyncLoad = SceneManager.LoadSceneAsync(_LevelProgression.levels[0].sceneName, LoadSceneMode.Additive);
    //         while (!asyncLoad.isDone) { yield return null; }
    //         Debug.Log($"{name}: Loaded level \"{_LevelProgression.levels[0].sceneName}\"");
    //     }
    //     if (SceneManager.GetActiveScene().name != "GameCore")
    //     {
    //         SceneManager.SetActiveScene(SceneManager.GetSceneByName("GameCore"));
    //     }

    //     GetCurrentLevel();
    //     StartLevel();
    // }

    // private IEnumerator LoadNextLevel()
    // {
    //     // Ensure that GameCore is the active scene
    //     if (SceneManager.GetActiveScene().name != "GameCore")
    //     {
    //         SceneManager.SetActiveScene(SceneManager.GetSceneByName("GameCore"));
    //     }

    //     // Unload current level
    //     AsyncOperation asyncUnload = SceneManager.UnloadSceneAsync(currentLevel.data.sceneName);
    //     while (!asyncUnload.isDone) { yield return null; }

    //     // Load next level
    //     int nextIndex = _LevelProgression.levels.IndexOf(currentLevel.data)+1;
    //     if (nextIndex >= _LevelProgression.levels.Count)
    //     {
    //         nextIndex = 0;
    //     }
    //     Debug.Log($"{name}: Attempting to load scene \"{_LevelProgression.levels[nextIndex].sceneName}\"");
    //     AsyncOperation asyncLoad = SceneManager.LoadSceneAsync(_LevelProgression.levels[nextIndex].sceneName, LoadSceneMode.Additive);
    //     while (!asyncLoad.isDone) { yield return null; }

    //     GetCurrentLevel();
    // }
}
