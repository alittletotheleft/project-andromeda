using UnityEngine;

public class MainMenu : MonoBehaviour
{
    [SerializeField] private SceneReference gameCoreScene;
    [SerializeField] private SceneLoadEvent _SceneLoad;
    
    public void OnPlayButtonClick()
    {
        _SceneLoad.Invoke(new SceneLoadEventOptions {
            sceneReference = gameCoreScene, setActive = true
        });
    }
}
