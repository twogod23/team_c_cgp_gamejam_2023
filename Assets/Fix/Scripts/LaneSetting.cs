using System.Collections;
using System.Collections.Generic;
using UnityEngine;


[CreateAssetMenu(menuName = "Game/LaneSettings")]
public class LaneSetting : ScriptableObject
{
    [Header("Camera Settings")]
    [Range(45.01f, 90f)] public float cameraAngle;
    [Range(0.01f, 90f)] public float cameraFov;
    public float cameraHeight;

    [Header("Lane Settings")]
    public float laneWidth = 1f;
    public float judgeLinePosition = 0f;
    public float judgeLineWidth = 1f;
}