using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

[CreateAssetMenu(fileName = "KeyBindings", menuName = "ScriptableObjects/KeyBindings", order = 1)]
public class KeyBindingConfig : ScriptableObject
{
    public List<LaneKeyBinding> laneKeyBindings = new List<LaneKeyBinding>();
}

[Serializable]
public class LaneKeyBinding
{
    public string laneName;
    public string binding;
}
