using System.Collections.Generic;
using UnityEngine;

public struct SceneChangeOptions
{
    public string scene;
}

[CreateAssetMenu(fileName = "New Scene Change Event", menuName = "ScriptableObjects/Events/Scene Change Event")]
public class SceneChangeEvent : ParamEvent<SceneChangeOptions> { }