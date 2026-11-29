using UnityEngine;

public class GameComplete : MonoBehaviour
{
    [SerializeField] private SceneLoadEvent _SceneLoad;
    [SerializeField] private SceneReference mainMenuScene;

    public void OnMainMenuButtonClick()
    {
        _SceneLoad.Invoke(new SceneLoadEventOptions {
            sceneReference = mainMenuScene, setActive = true
        });
    }
}
