using System;
using UnityEngine;

[Serializable]
public struct AsteroidEventOptions
{
    public Vector3 position;
    public Vector3 normalizedPosition;
}

[CreateAssetMenu(fileName = "New Asteroid Event", menuName = "ScriptableObjects/Events/Asteroid Event")]
public class AsteroidEvent : ParamEvent<AsteroidEventOptions> { }