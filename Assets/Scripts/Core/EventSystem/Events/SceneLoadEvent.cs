using System;
using UnityEngine;

[Serializable]
public struct SceneLoadEventOptions
{
    public SceneReference sceneReference;
    public bool setActive;
}

[CreateAssetMenu(fileName = "New Scene Load Event", menuName = "ScriptableObjects/Events/Scene Load Event")]
public class SceneLoadEvent : ParamEvent<SceneLoadEventOptions> { }