using UnityEngine;

public class GameManager : MonoBehaviour
{
    private LevelsManager levelsManager;
    private ShipManager shipManager;
    private UIManager uIManager;
    
    private void Awake()
    {
        levelsManager = GetComponentInChildren<LevelsManager>();
        shipManager = GetComponentInChildren<ShipManager>();
        uIManager = GetComponentInChildren<UIManager>();
    }   
     
    private void Start()
    {
        // Start game at Level 1   
    }
}
