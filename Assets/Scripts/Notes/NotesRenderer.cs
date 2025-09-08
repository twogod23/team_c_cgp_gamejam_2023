using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// ノーツの描画を担当するレンダラークラス
/// </summary>
public class NotesRenderer : MonoBehaviour
{
    #region Constants
    private const float NOTE_DESTROY_TIME_OFFSET = 0.25f;
    #endregion

    #region Serialized Fields
    [Header("Settings")]
    [SerializeField] private VisualSetting visualSettings;
    [SerializeField] private GameSetting gameSettings;
    [SerializeField] private NoteTimeGenerator noteTimeGenerator;
    
    [Header("Note Configuration")]
    [SerializeField] private float noteHeight = 0.25f;
    [SerializeField] private float notesSpeed;
    
    [Header("Time Source")]
    [SerializeField] private MonoBehaviour timeSourceObj;
    #endregion
    
    #region Private Fields
    private ITimeSource timeSource;
    private Material noteMaterial;

    /// <summary>
    /// ノーツレーンごとの情報をまとめるクラス
    /// </summary>
    private class NotesLane
    {
        public Queue<float> passiveNoteQueue;
        public Queue<float> activeNoteQueue;
        public List<Matrix4x4> noteMatrices = new List<Matrix4x4>();
    }

    private NotesLane[] lanes;
    private float currentTime;
    private float previousTime;
    private Mesh noteMesh;
    private float generateLength;
    private float nearZ;
    #endregion

    #region Unity Lifecycle
    /// <summary>
    /// 初期化処理
    /// </summary>
    private void Start()
    {
        Initialize();
    }

    /// <summary>
    /// 毎フレーム呼ばれる更新処理
    /// </summary>
    private void Update()
    {
        UpdateCurrentTime();
        ProcessNotes();
    }

    private void LateUpdate()
    {
        RenderNotes();
    }
    #endregion

    #region Initialization
    /// <summary>
    /// コンポーネントの初期化
    /// </summary>
    private void Initialize()
    {
        InitializeTimeSource();
        CreateNoteMesh();
        CreateNoteMaterial();
        CalculateLaneParameters();
        InitializeNoteLanes();
    }

    /// <summary>
    /// タイムソースの初期化
    /// </summary>
    private void InitializeTimeSource()
    {
        if (timeSourceObj != null)
        {
            timeSource = timeSourceObj.GetComponent<ITimeSource>();
        }
    }

    /// <summary>
    /// レーンパラメーターの計算
    /// </summary>
    private void CalculateLaneParameters()
    {
        LaneCalculationResult result = LaneCalculationUtility.CalculateLane(visualSettings);
        generateLength = result.length - visualSettings.judgeLineLength;
        nearZ = result.nearZ;
    }

    /// <summary>
    /// ノーツレーンの初期化
    /// </summary>
    private void InitializeNoteLanes()
    {
        lanes = new NotesLane[gameSettings.laneCount];
        for (int i = 0; i < gameSettings.laneCount; i++)
        {
            lanes[i] = new NotesLane
            {
                activeNoteQueue = new Queue<float>(),
                passiveNoteQueue = new Queue<float>(noteTimeGenerator.NoteTimes[i])
            };
        }
    }
    #endregion

    #region Mesh Creation
    /// <summary>
    /// ノートメッシュの作成
    /// </summary>
    private void CreateNoteMesh()
    {
        // ノーツのメッシュをスプライトから生成
        noteMesh = MeshGenerator.CreateQuadMesh(1,1, visualSettings.noteSprite);
        
        // ノーツの高さに合わせてスケーリング
        noteMesh.RecalculateNormals();
    }
    
    private void CreateNoteMaterial()
    {
        noteMaterial = MeshGenerator.CreateMaterial(visualSettings.noteSprite);
    }
    #endregion

    #region Update Methods
    /// <summary>
    /// 現在時刻の更新
    /// </summary>
    private void UpdateCurrentTime()
    {
        previousTime = currentTime;
        // TimeSourceがあればそれを使用、なければTime.timeを使用
        currentTime = timeSource?.Now ?? Time.time;
    }

    /// <summary>
    /// ノート処理のメイン関数
    /// </summary>
    private void ProcessNotes()
    {
        ActivateUpcomingNotes();
        DeactivatePastNotes();
        UpdateNotesPosition();
    }

    /// <summary>
    /// 生成タイミングが来たノーツをアクティブ化
    /// </summary>
    private void ActivateUpcomingNotes()
    {
        for (int i = 0; i < lanes.Length; i++)
        {
            if (lanes[i].passiveNoteQueue.Count == 0) continue;

            float timing = lanes[i].passiveNoteQueue.Peek();
            float timeDiff = timing - currentTime;
            float generateTime = generateLength / notesSpeed;

            if (timeDiff < generateTime)
            {
                lanes[i].activeNoteQueue.Enqueue(timing);
                lanes[i].passiveNoteQueue.Dequeue();
            }
        }
    }

    /// <summary>
    /// 判定ラインを通過したノーツを削除
    /// </summary>
    private void DeactivatePastNotes()
    {
        for (int i = 0; i < lanes.Length; i++)
        {
            if (lanes[i].activeNoteQueue.Count == 0) continue;

            float timing = lanes[i].activeNoteQueue.Peek();
            float timeDiff = timing - currentTime;
            float destroyTime = -visualSettings.judgeLineLength / notesSpeed - NOTE_DESTROY_TIME_OFFSET;

            // 判定ラインから十分遠ざかったノーツを削除
            if (timeDiff < destroyTime)
            {
                lanes[i].activeNoteQueue.Dequeue();
            }
        }
    }

    /// <summary>
    /// すべてのアクティブノーツの位置を更新
    /// </summary>
    private void UpdateNotesPosition()
    {
        for (int i = 0; i < lanes.Length; i++)
        {
            UpdateLaneNotesPositionWithInterpolation(i);
        }
    }

    /// <summary>
    /// 特定のレーンのノーツ位置を更新
    /// </summary>
    /// <param name="laneIndex">レーンインデックス</param>
    private void UpdateLaneNotesPosition(int laneIndex)
    {
        lanes[laneIndex].noteMatrices.Clear();
        
        if (lanes[laneIndex].activeNoteQueue.Count == 0) return;

        foreach (float timing in lanes[laneIndex].activeNoteQueue)
        {
            float timeDiff = timing - currentTime;
            float z = notesSpeed * timeDiff + visualSettings.judgeLineLength + nearZ;
            float noteXPosition = CalculateNoteXPosition(laneIndex);

            Vector3 position = new Vector3(noteXPosition, -visualSettings.cameraHeight + 0.001f, z);
            Quaternion rotation = Quaternion.Euler(90, 0, 0);
            Matrix4x4 matrix = Matrix4x4.TRS(position, rotation, Vector3.one);
            lanes[laneIndex].noteMatrices.Add(matrix);
        }
    }
    
    private void UpdateLaneNotesPositionWithInterpolation(int laneIndex)
    {
        // Time.deltaTimeで補間係数を計算
        float renderTime = Mathf.Lerp(previousTime, currentTime, 1.0f);

        // 指定されたレーンのノーツ位置を計算・描画
        lanes[laneIndex].noteMatrices.Clear();
        foreach (float timing in lanes[laneIndex].activeNoteQueue)
        {
            float timeDiff = timing - renderTime;
            float z = notesSpeed * timeDiff + visualSettings.judgeLineLength + nearZ;
            float noteXPosition = CalculateNoteXPosition(laneIndex);
            Vector3 position = new Vector3(noteXPosition, -visualSettings.cameraHeight + 0.001f, z);
            Quaternion rotation = Quaternion.Euler(90, 0, 0);
            Matrix4x4 matrix = Matrix4x4.TRS(position, rotation, Vector3.one);
            lanes[laneIndex].noteMatrices.Add(matrix);
        }
    }

    /// <summary>
    /// ノーツのX位置を計算
    /// </summary>
    /// <param name="laneIndex">レーンインデックス</param>
    /// <returns>ノーツのX座標</returns>
    private float CalculateNoteXPosition(int laneIndex)
    {
        float totalWidth = visualSettings.laneWidth * (gameSettings.laneCount - 1);
        return -totalWidth * 0.5f + visualSettings.laneWidth * laneIndex;
    }
    #endregion

    #region Rendering
    /// <summary>
    /// ノーツの描画
    /// </summary>
    private void RenderNotes()
    {
        for (int i = 0; i < lanes.Length; i++)
        {
            if (lanes[i].noteMatrices.Count > 0)
            {
                Graphics.DrawMeshInstanced(noteMesh, 0, noteMaterial, lanes[i].noteMatrices);
            }
        }
    }
    #endregion

    #region Public Methods
    /// <summary>
    /// 判定結果イベントの処理
    /// </summary>
    /// <param name="judgeData">判定データ</param>
    public void JudgedEventHandler(JudgeData judgeData)
    {
        int lane = judgeData.lane;
        TimingEvaluation evaluation = judgeData.evaluation;

        // 有効な判定結果ならノーツを削除
        if (IsValidJudgment(evaluation) && IsValidLane(lane))
        {
            RemoveNoteFromLane(lane);
        }
    }

    /// <summary>
    /// 判定が有効かどうかをチェック
    /// </summary>
    /// <param name="evaluation">判定評価</param>
    /// <returns>有効な判定かどうか</returns>
    private bool IsValidJudgment(TimingEvaluation evaluation)
    {
        return evaluation != TimingEvaluation.NONE && evaluation != TimingEvaluation.IGNORE;
    }

    /// <summary>
    /// レーン番号が有効かどうかをチェック
    /// </summary>
    /// <param name="laneIndex">レーンインデックス</param>
    /// <returns>有効なレーンかどうか</returns>
    private bool IsValidLane(int laneIndex)
    {
        return laneIndex >= 0 && laneIndex < lanes.Length && lanes[laneIndex].activeNoteQueue.Count > 0;
    }

    /// <summary>
    /// 指定されたレーンからノーツを削除
    /// </summary>
    /// <param name="laneIndex">レーンインデックス</param>
    private void RemoveNoteFromLane(int laneIndex)
    {
        lanes[laneIndex].activeNoteQueue.Dequeue();
    }
    #endregion
}
