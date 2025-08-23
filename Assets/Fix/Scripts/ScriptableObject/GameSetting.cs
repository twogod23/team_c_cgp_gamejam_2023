using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "GameSetting", menuName = "Game/GameSetting", order = 1)]
public class GameSetting : ScriptableObject
{
    [Header("Game Settings")]
    public byte laneCount = 4;

    [Header("Timing Settings")]
    public float perfectTimingWindow = 0.05f;
    public float greatTimingWindow = 0.1f;
    public float goodTimingWindow = 0.2f;
    public float badTimingWindow = 0.3f;
    public float missTimingWindow = 0.5f;
}
