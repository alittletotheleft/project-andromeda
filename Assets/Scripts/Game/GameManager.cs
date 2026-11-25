using UnityEngine;

public class GameManager : MonoBehaviour
{
    [Header("Data")]
    [SerializeField] private GameState _GameState;
    [SerializeField] private ShipScreens _ShipScreens;

    [Header("Ship Screens")]
    [SerializeField] private ShipScreen navigationScreen;
    [SerializeField] private ShipScreen fuelScreen;
    [SerializeField] private ShipScreen temperatureScreen;
    [SerializeField] private ShipScreen oxygenScreen;
    [SerializeField] private ShipScreen menuScreen;
    private UIManager uIManager;
    
    private void Awake()
    {
        uIManager = GetComponentInChildren<UIManager>();
    }   
     
    private void Start()
    {
        // Start game at Level 1   
    }
}
