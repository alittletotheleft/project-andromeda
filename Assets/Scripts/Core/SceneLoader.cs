using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneLoader : MonoBehaviour
{
    public void OnSceneChange(string scene)
    {
        SceneManager.LoadScene(scene, LoadSceneMode.Additive);
    }
}
