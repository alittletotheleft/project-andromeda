using UnityEngine;

public class GameManager : MonoBehaviour
{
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
