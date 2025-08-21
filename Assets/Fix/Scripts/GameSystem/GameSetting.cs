using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "GameSetting", menuName = "Game/GameSetting", order = 1)]
public class GameSetting : ScriptableObject
{
    [Header("Game Settings")]
    public byte laneCount = 4;
}
