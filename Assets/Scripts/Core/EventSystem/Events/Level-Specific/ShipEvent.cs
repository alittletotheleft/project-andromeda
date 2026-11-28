using System;
using UnityEngine;

[Serializable]
public struct ShipEventOptions
{
    public Vector3 normalizedPosition;
    public float normalizedHealth;
}

[CreateAssetMenu(fileName = "New Ship Event", menuName = "ScriptableObjects/Events/Ship Event")]
public class ShipEvent : ParamEvent<ShipEventOptions> { }