using System;
using UnityEngine;

[Serializable]
public struct SceneLoadOptions
{
    public string scene;
}

[CreateAssetMenu(fileName = "New Scene Load Event", menuName = "ScriptableObjects/Events/Scene Load Event")]
public class SceneLoadEvent : ParamEvent<SceneLoadOptions> { }