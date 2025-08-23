using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public enum InputPhase
{
    Pressed,
    Released,
}

[Serializable]
public struct InputData
{
    public int lane;      // 0-based lane index
    public InputPhase phase;
    public float time;   // 判定用の絶対時間（秒）

    public InputData(int lane, InputPhase phase, float time)
    {
        this.lane = lane;
        this.phase = phase;
        this.time = time;
    }
}

/// <summary>
/// 指定されたキーの入力を可視し、入力されたときの時間を通知するクラス
/// </summary>
public class PlayerInput : MonoBehaviour
{
    [SerializeField] private KeyCode[] keys; // インデックスはレーンのインデックスに対応する
    [SerializeField] private MonoBehaviour timeSourceObj;
    private ITimeSource timeSource;

    [SerializeField] private UnityEvent<InputData> onInputEvent;


    private void Start()
    {
        if (timeSourceObj != null) timeSource = timeSourceObj.GetComponent<ITimeSource>();
    }

    private void Update()
    {
        for (int i = 0; i < keys.Length; i++)
        {
            KeyCode key = keys[i];
            if (Input.GetKeyDown(key))
            {
                float currentTime = timeSource.Now;
                InputData inputData = new InputData(i, InputPhase.Pressed, currentTime);
                onInputEvent?.Invoke(inputData);
            }

            if (Input.GetKeyUp(key))
            {
                float currentTime = timeSource.Now;
                InputData inputData = new InputData(i, InputPhase.Released, currentTime);
                onInputEvent?.Invoke(inputData);
            }
        }
    }
}
