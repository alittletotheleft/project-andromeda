using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public struct SceneUnloadEventOptions
{
    public SceneReference scene;
}

[CreateAssetMenu(fileName = "New Scene Unload Event", menuName = "ScriptableObjects/Events/Scene Unload Event")]
public class SceneUnloadEvent : ParamEvent<SceneUnloadEventOptions> { }