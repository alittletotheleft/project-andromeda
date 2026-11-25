using System.Collections.Generic;
using UnityEngine;

public struct SceneUnloadOptions
{
    public string scene;
}

[CreateAssetMenu(fileName = "New Scene Unload Event", menuName = "ScriptableObjects/Events/Scene Unload Event")]
public class SceneUnloadEvent : ParamEvent<SceneUnloadOptions> { }