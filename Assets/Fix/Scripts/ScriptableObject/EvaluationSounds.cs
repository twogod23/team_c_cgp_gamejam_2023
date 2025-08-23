using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "EvaluationSounds", menuName = "Game/EvaluationSounds", order = 1)]
public class EvaluationSounds : ScriptableObject
{
    [Header("Evaluation Sounds")]
    public AudioClip perfect;
    public AudioClip great;
    public AudioClip good;
    public AudioClip bad;
    public AudioClip miss;
}
