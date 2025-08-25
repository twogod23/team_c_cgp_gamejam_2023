using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum NoteType
{
    Tap,
    Hold
}

public struct NoteData
{
    public float time;
    public NoteType type;
}

/// <summary>
/// ノーツが叩かれるタイミングを計算し、Queueに代入するクラス
/// </summary>
public class NoteTimeGenerator : MonoBehaviour
{
    private string songName = "kiminojuusei-easy";

    private Queue<float>[] noteTimes;
    public Queue<float>[] NoteTimes { get { return noteTimes; } private set { noteTimes = value; } }

    private void Awake()
    {
        int arraySize = 4; // レーンの数

        // 配列を初期化
        noteTimes = new Queue<float>[arraySize];

        // それぞれの要素のQueueを初期化
        for (int i = 0; i < arraySize; i++)
        {
            noteTimes[i] = new Queue<float>();
        }

        Load();
    }
    
    private void Load()
    {
        // jsonファイルを参照
        TextAsset textAsset = Resources.Load<TextAsset>(songName);
        if (textAsset == null)
        {
            Debug.LogError($"Resourcesに {songName} が見つかりません。");
            return;
        }
        string inputString = textAsset.text;
        Data1 inputJson = JsonUtility.FromJson<Data1>(inputString);

        // 全ノーツ数を取得
        int totalNotes = inputJson.notes.Length;

        for (int i = 0; i < totalNotes; i++)
        {
            // ノーツのタイミングを計算
            float beatSec = 60f / inputJson.BPM;
            // ノーツのタイミングを計算（拍数 × 1拍の長さ + オフセット）
            float time = inputJson.notes[i].num / inputJson.notes[i].LPB * beatSec;

            int lane = inputJson.notes[i].block;

            if (lane >= 0 && lane < noteTimes.Length)
            {
                noteTimes[lane].Enqueue(time);
            }
            else
            {
                Debug.LogWarning($"ノート番号{i}のlane値が想定されていません: {lane}");
            }
        }
    }
}
