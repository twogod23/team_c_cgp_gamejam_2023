using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "EvaluationSprites", menuName = "Game/EvaluationSprites", order = 1)]
public class EvaluationSprites : ScriptableObject
{
    [Header("Evaluation Sprites")]
    public Sprite perfect;
    public Sprite great;
    public Sprite good;
    public Sprite bad;
    public Sprite miss;
    public Vector2 displayPosition;
}
