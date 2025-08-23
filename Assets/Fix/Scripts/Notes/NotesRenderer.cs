using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NotesRenderer : MonoBehaviour
{
    [SerializeField] private VisualSetting vs;
    [SerializeField] private GameSetting gs;
    [SerializeField] private NoteTimeGenerator ntg;
    [SerializeField] private float noteHeight = 0.25f;
    [SerializeField] private float notesSpeed;

    [SerializeField] private MonoBehaviour timeSourceObj;
    private ITimeSource timeSource;

    // ノーツレーンごとの情報をまとめるクラス
    private class NotesLane
    {
        public Queue<float> passiveNoteQueue;
        public Queue<float> activeNoteQueue;
        public List<Matrix4x4> noteMatrices = new List<Matrix4x4>();
    }

    private NotesLane[] lanes;

    public float currentTime;
    private Mesh noteMesh;
    private float generateLength;
    private float nearZ;

    private void Start()
    {
        Initialize();
    }

    private void Update()
    {
        currentTime = timeSource.Now;
        //currentTime = Time.time;
        ActivateUpcomingNotes();
        DeactivatePastNotes();
        UpdateNotesPosition();
        RenderNotes();
    }

    private void Initialize()
    {
        if (timeSourceObj != null) timeSource = timeSourceObj.GetComponent<ITimeSource>();

        CreateNoteMesh();

        // レーンの位置計算
        LaneCalculationResult r = LaneCalculationUtility.CalculateLane(vs);
        generateLength = r.length - vs.judgeLineLength;
        nearZ = r.nearZ;

        // ノーツレーンの初期化
        lanes = new NotesLane[gs.laneCount];
        for (int i = 0; i < gs.laneCount; i++)
        {
            lanes[i] = new NotesLane();
            lanes[i].activeNoteQueue = new Queue<float>();
            lanes[i].passiveNoteQueue = new Queue<float>(ntg.NoteTimes[i]);
        }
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
        for (int i = 0; i < lanes.Length; i++)
        {
            if (lanes[i].passiveNoteQueue.Count != 0)
            {
                float timing = lanes[i].passiveNoteQueue.Peek();
                float timeDiff = timing - currentTime;
                float generateTime = generateLength / notesSpeed;

                if (timeDiff < generateTime)
                {
                    lanes[i].activeNoteQueue.Enqueue(timing);
                    lanes[i].passiveNoteQueue.Dequeue();
                    //Debug.Log("Note added: " + timing);
                }
            }
        }
    }

    private void DeactivatePastNotes()
    {
        for (int i = 0; i < lanes.Length; i++)
        {
            if (lanes[i].activeNoteQueue.Count != 0)
            {
                float timing = lanes[i].activeNoteQueue.Peek();
                float timeDiff = timing - currentTime;
                float destroyTime = -vs.judgeLineLength / notesSpeed - 0.25f; // 少し余裕を持たせる

                // 判定ラインからnearZに到達したノーツを削除
                if (timeDiff < destroyTime)
                {
                    lanes[i].activeNoteQueue.Dequeue();
                }
            }
        }
    }

    // すべてのノーツの位置を更新
    private void UpdateNotesPosition()
    {
        for (int i = 0; i < lanes.Length; i++)
        {
            lanes[i].noteMatrices.Clear();
            if (lanes[i].activeNoteQueue.Count != 0)
            {
                foreach (float timing in lanes[i].activeNoteQueue)
                {
                    float timeDiff = timing - currentTime;
                    float z = notesSpeed * timeDiff + vs.judgeLineLength + nearZ;
                    float noteXPosition = -vs.laneWidth * 0.5f * (gs.laneCount - 1) + vs.laneWidth * i;

                    Vector3 position = new Vector3(noteXPosition, -vs.cameraHeight + 0.001f, z);
                    Quaternion rotation = Quaternion.Euler(90, 0, 0);
                    Matrix4x4 matrix = Matrix4x4.TRS(position, rotation, Vector3.one);
                    lanes[i].noteMatrices.Add(matrix);
                }
            }
        }
    }

    // ノーツを描画
    private void RenderNotes()
    {
        for (int i = 0; i < lanes.Length; i++)
        {
            if (lanes[i].noteMatrices.Count > 0)
            {
                // 複数のノーツを一度に描画
                Graphics.DrawMeshInstanced(noteMesh, 0, vs.noteMaterial, lanes[i].noteMatrices);
            }
        }
    }

    public void JudgedEventHandler(JudgeData judgeData)
    {
        int lane = judgeData.lane;
        TimingEvaluation evaluation = judgeData.evaluation;

        // 判定結果がNONE, IGNORE以外ならノーツを削除
        if (evaluation != TimingEvaluation.NONE && evaluation != TimingEvaluation.IGNORE )
        {
            if (lanes[lane].activeNoteQueue.Count != 0)
            {
                lanes[lane].activeNoteQueue.Dequeue();
            }
        }
    }
}
