using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// ノーツが叩かれるタイミングを計算し、Queueに代入するクラス
/// </summary>
public class NoteTimeGanerator : MonoBehaviour
{
    private string songName;

    private Queue<float>[] noteTimes;
    private float notesSpeed; // ノーツの速度（ノーツの生成に必要）

    [SerializeField] private GameObject noteObj;

    private void Start()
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

        int totalNotes = inputJson.notes.Length;

        for (int i = 0; i < totalNotes; i++)
        {
            // ノーツのタイミングを計算
            float interval = 60 / (inputJson.BPM * (float)inputJson.notes[i].LPB);
            float beatSec = interval * (float)inputJson.notes[i].LPB;
            float time = (beatSec * inputJson.notes[i].num / (float)inputJson.notes[i].LPB) + inputJson.offset * 0.01f;

            int lane = inputJson.notes[i].block;

            if (lane >= 0 && lane < noteTimes.Length)
            {
                //float notePos;
                float z = time * notesSpeed;
                noteTimes[lane].Enqueue(time);

                //if (lane == 4) notePos = 1.5f;
                //else notePos = lane;

                //GameObject instantiatedNote = Instantiate(noteObj, new Vector3(notePos - 1.5f, 0.55f, z), Quaternion.identity);
            }
            else
            {
                Debug.LogWarning($"ノート番号{i}のlane値が不正です: {lane}");
            }
        }
    }
}
