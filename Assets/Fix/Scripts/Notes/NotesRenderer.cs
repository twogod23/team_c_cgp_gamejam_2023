using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NotesRenderer : MonoBehaviour
{
    [SerializeField] private VisualSetting vs;
    [SerializeField] private GameSetting gs;
    [SerializeField] private NoteTimeGenerator ntg;
    [SerializeField] private float noteHeight = 0.25f;
    [SerializeField] private float newTiming;
    [SerializeField] private float notesSpeed;

    private Queue<float>[] passiveNoteQueueArray;
    private Queue<float>[] activeNoteQueueArray;
    private List<Matrix4x4> noteMatrices = new List<Matrix4x4>();

    public float currentTime = 0f;
    private Mesh noteMesh;
    private float generateLength;
    private float nearZ;

    private void Start()
    {
        CreateNoteMesh();

        LaneCalculationResult r = LaneCalculationUtility.CalculateLane(vs);
        generateLength = r.length - vs.judgeLineLength;
        nearZ = r.nearZ;

        Debug.Log(r.length);

        passiveNoteQueueArray = new Queue<float>[gs.laneCount];
        activeNoteQueueArray = new Queue<float>[gs.laneCount];

        for (int i = 0; i < gs.laneCount; i++)
        {
            passiveNoteQueueArray[i] = new Queue<float>();
            activeNoteQueueArray[i] = new Queue<float>();
        }

        for (int i = 0; i < passiveNoteQueueArray.Length; i++)
        {
            passiveNoteQueueArray[i] = ntg.NoteTimes[i];

            Debug.Log("PassiveNoteQueueArrayの要素数：" + passiveNoteQueueArray[i].Count);
        }
    }

    private void Update()
    {
        //currentTime = AudioSettings.dspTime;
        currentTime += Time.deltaTime;
        ActivateUpcomingNotes();
        DeactivatePastNotes();
        UpdateNotesPosition();
        RenderNotes();
    }

    private void CreateNoteMesh()
    {
        noteMesh = new Mesh();

        float noteWidth = vs.laneWidth;

        Vector3[] vertices = new Vector3[]
        {
            new Vector3(-noteWidth/2, -noteHeight, 0),
            new Vector3(noteWidth/2, -noteHeight, 0),
            new Vector3(-noteWidth/2, noteHeight, 0),
            new Vector3(noteWidth/2, noteHeight, 0)
        };

        int[] triangles = new int[] { 0, 2, 1, 2, 3, 1 };
        Vector2[] uvs = new Vector2[] { new Vector2(0, 0), new Vector2(1, 0), new Vector2(0, 1), new Vector2(1, 1) };

        noteMesh.vertices = vertices;
        noteMesh.triangles = triangles;
        noteMesh.uv = uvs;
        noteMesh.RecalculateNormals();
    }

    private void ActivateUpcomingNotes()
    {
        for (int i = 0; i < passiveNoteQueueArray.Length; i++)
        {
            if (passiveNoteQueueArray[i].Count != 0)
            {
                float timing = passiveNoteQueueArray[i].Peek();
                float timeDiff = timing - currentTime;
                float generateTime = generateLength / notesSpeed;

                if (timeDiff < generateTime)
                {
                    Debug.Log(timeDiff);
                    activeNoteQueueArray[i].Enqueue(timing);
                    passiveNoteQueueArray[i].Dequeue();
                    //Debug.Log("Note added: " + timing);
                }
            }
        }
    }

    private void DeactivatePastNotes()
    {
        for (int i = 0; i < activeNoteQueueArray.Length; i++)
        {
            if (activeNoteQueueArray[i].Count != 0)
            {
                float timing = activeNoteQueueArray[i].Peek();
                float timeDiff = timing - currentTime;
                float destroyTime = -vs.judgeLineLength / notesSpeed;

                // 判定ラインからnearZに到達したノーツを削除
                if (timeDiff < destroyTime)
                {
                    Debug.Log(timeDiff);
                    activeNoteQueueArray[i].Dequeue();
                    //Debug.Log("Note removed: " + timing);
                }
            }
        }
    }

    // すべてのノーツの位置を更新
    private void UpdateNotesPosition()
    {
        noteMatrices.Clear();
        for (int i = 0; i < activeNoteQueueArray.Length; i++)
        {
            if (activeNoteQueueArray[i].Count != 0)
            {
                foreach (float timing in activeNoteQueueArray[i])
                {
                    float timeDiff = timing - currentTime;
                    float z = notesSpeed * timeDiff + vs.judgeLineLength + nearZ;
                    float noteXPosition = -vs.laneWidth * 0.5f * (gs.laneCount - 1) + vs.laneWidth * i;

                    Vector3 position = new Vector3(noteXPosition, -vs.cameraHeight + 0.001f, z);
                    Quaternion rotation = Quaternion.Euler(90, 0, 0);
                    Matrix4x4 matrix = Matrix4x4.TRS(position, rotation, Vector3.one);
                    noteMatrices.Add(matrix);
                }
            }
        }
    }

    // ノーツを描画
    private void RenderNotes()
    {
        if (noteMatrices.Count > 0)
        {
            // 複数のノーツを一度に描画
            Graphics.DrawMeshInstanced(noteMesh, 0, vs.noteMaterial, noteMatrices);
        }
    }
}
