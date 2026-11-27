using UnityEngine;

[CreateAssetMenu(fileName = "Ship Components", menuName = "ScriptableObjects/Data/Ship Components")]
public class ShipComponents : ScriptableObject
{
    public Ship ship;
    public SteeringWheel steeringWheel;
}
