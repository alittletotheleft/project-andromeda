using UnityEngine;

public class MainMenu : MonoBehaviour
{
    [SerializeField] private SceneReference gameCoreScene;
    [SerializeField] private SceneLoadEvent _SceneLoad;
    [SerializeField] private MusicEvent _MusicPlay;
    [SerializeField] private MusicEvent _MusicAllStop;
    [SerializeField] private MusicData music;
    
    private void Start()
    {
        _MusicPlay.Invoke(new MusicEventOptions {
            data = music, crossfadeDuration = music.CrossfadeDuration
        });
    }

    public void OnPlayButtonClick()
    {
        _MusicAllStop.Invoke(new MusicEventOptions {
            crossfadeDuration = 2f
        });
        _SceneLoad.Invoke(new SceneLoadEventOptions {
            sceneReference = gameCoreScene, setActive = true
        });
    }
}
