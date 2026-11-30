using System.Collections.Generic;
using UnityEngine;

public enum MenuScreens
{
    INFO,
    SETTINGS,
    EXIT
}

public class MenuScreenManager : MonoBehaviour
{
    [System.Serializable]
    public class MenuEntry
    {
        public MenuScreens screen;
        public GameObject root;
    }
    
    [SerializeField] private List<MenuEntry> menus = new List<MenuEntry>();
    [SerializeField] private MenuScreens startingScreen = MenuScreens.INFO;

    private readonly Dictionary<MenuScreens, GameObject> _lookup = new Dictionary<MenuScreens, GameObject>();
    private MenuScreens _current;

    public MenuScreens Current => _current;
    
    public void ActivateInfoMenu() => Show(MenuScreens.INFO);
    public void ActivateSettingsMenu() => Show(MenuScreens.SETTINGS);
    public void ActivateExitMenu() => Show(MenuScreens.EXIT);

    private void Awake()
    {
        _lookup.Clear();
        foreach (var entry in menus)
        {
            if (entry.root == null) continue;
            if (_lookup.ContainsKey(entry.screen))
            {
                Debug.LogWarning($"[MenuScreenManager] Duplicate entry for {entry.screen}", this);
                continue;
            }
            _lookup.Add(entry.screen, entry.root);
        }
    }

    private void OnEnable()
    {
        Show(startingScreen);
    }
    
    public void Show(MenuScreens screen)
    {
        if (!_lookup.TryGetValue(screen, out var target))
        {
            Debug.LogWarning($"[MenuScreenManager] No menu registered for {screen}", this);
            return;
        }

        foreach (var kvp in _lookup)
            kvp.Value.SetActive(kvp.Key == screen);

        _current = screen;
    }

    public void QuitGame()
    {
        if (_lookup.TryGetValue(MenuScreens.EXIT, out var exitMenu))
            exitMenu.SetActive(false);

        Debug.Log("Quit Game");
    }
}