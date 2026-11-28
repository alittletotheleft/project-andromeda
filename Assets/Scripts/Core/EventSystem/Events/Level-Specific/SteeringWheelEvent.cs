using System;
using UnityEngine;

[Serializable]
public struct SteeringWheelEventOptions
{
    public float normalizedTurn;
}

[CreateAssetMenu(fileName = "New Steering Wheel Event", menuName = "ScriptableObjects/Events/Steering Wheel Event")]
public class SteeringWheelEvent : ParamEvent<SteeringWheelEventOptions> { }