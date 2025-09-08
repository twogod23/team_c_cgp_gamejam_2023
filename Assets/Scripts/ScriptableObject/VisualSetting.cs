using System.Collections;
using System.Collections.Generic;
using UnityEngine;


[CreateAssetMenu(menuName = "Game/VisualSettings")]
public class VisualSetting : ScriptableObject
{
    [Header("Camera Settings")]
    [Range(45.01f, 90f)] public float cameraAngle;
    [Range(0.01f, 90f)] public float cameraFov;
    public float cameraHeight;

    [Header("Lane Settings")]
    public float laneWidth = 1f;
    public float judgeLineLength = 0f;
    public float judgeLineHeight = 1f;

    public Material laneMaterial;
    public Material tappedLaneMaterial;
    public Material judgeLineMaterial;
    public Material noteMaterial;
    public Sprite noteSprite;
}