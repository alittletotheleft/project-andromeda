using UnityEngine;

public class GameComplete : MonoBehaviour
{
    [SerializeField] private SceneLoadEvent _SceneLoad;
    [SerializeField] private SceneReference mainMenuScene;
    [SerializeField] private MusicEvent _MusicPlay;
    [SerializeField] private MusicEvent _MusicAllStop;
    [SerializeField] private MusicData music;

    private void Start()
    {
        _MusicPlay.Invoke(new MusicEventOptions {
            data = music, crossfadeDuration = music.CrossfadeDuration
        });
    }

    public void OnMainMenuButtonClick()
    {
        _SceneLoad.Invoke(new SceneLoadEventOptions {
            sceneReference = mainMenuScene, setActive = true
        });
    }
}
