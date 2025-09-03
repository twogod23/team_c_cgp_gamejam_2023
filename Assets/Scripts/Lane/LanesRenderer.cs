using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using DG.Tweening;

/// <summary>
/// レーンと判定ラインの描画を担当するレンダラークラス
/// </summary>
public class LanesRenderer : MonoBehaviour
{
    #region Constants
    private const float TAPPED_ANIMATION_DURATION = 0.1f;
    private const float VERTICAL_ROTATION_ANGLE = 90f;
    private const float JUDGE_LINE_Y_OFFSET = 0.001f;
    #endregion

    #region Serialized Fields
    [Header("Camera Settings")]
    [SerializeField] private Camera mainCamera;
    
    [Header("Visual Settings")]
    [SerializeField] private VisualSetting visualSettings;
    
    [Header("Lane Configuration")]
    [SerializeField] private int laneCount;
    #endregion

    #region Private Fields
    private List<Material> laneMaterials = new List<Material>();
    private Material tappedMaterial;
    private Mesh laneMesh;
    private Mesh judgeLineMesh;
    private List<Matrix4x4> laneMatrices = new List<Matrix4x4>();
    private Matrix4x4 judgeLineMatrix;
    #endregion

    #region Unity Lifecycle
    /// <summary>
    /// 初期化処理
    /// </summary>
    private void Start()
    {
        InitializeRenderSettings();
        InitializeMaterials();
    }

    /// <summary>
    /// 毎フレーム呼ばれる描画処理
    /// </summary>
    private void Update()
    {
        RenderLanes();
    }
    #endregion

    #region Initialization
    /// <summary>
    /// マテリアルの初期化
    /// </summary>
    private void InitializeMaterials()
    {
        // レーンマテリアルの初期化
        for (int i = 0; i < laneCount; i++)
        {
            laneMaterials.Add(new Material(visualSettings.laneMaterial));
        }
        
        // タップ時のマテリアルの初期化
        tappedMaterial = new Material(visualSettings.tappedLaneMaterial);
    }

    /// <summary>
    /// レンダリング設定の初期化
    /// </summary>
    private void InitializeRenderSettings()
    {
        if (visualSettings != null)
        {
            CreateLane();
            CreateJudgeLine();
            SetCamera();
        }
    }
    #endregion

    #region Camera Setup
    /// <summary>
    /// カメラの設定を更新
    /// </summary>
    private void SetCamera()
    {
        if (mainCamera != null && visualSettings != null)
        {
            mainCamera.transform.rotation = Quaternion.Euler(visualSettings.cameraAngle, 0, 0);
            mainCamera.fieldOfView = visualSettings.cameraFov;
        }
    }
    #endregion

    #region Mesh Creation
    /// <summary>
    /// レーンメッシュの作成
    /// </summary>
    private void CreateLane()
    {
        if (visualSettings == null) return;

        laneMesh = new Mesh();
        LaneCalculationResult laneResult = LaneCalculationUtility.CalculateLane(visualSettings);

        // レーンの頂点データを作成
        Vector3[] vertices = CreateLaneVertices(laneResult);
        int[] triangles = { 0, 2, 1, 2, 3, 1 };
        Vector2[] uvs = { new Vector2(0, 0), new Vector2(1, 0), new Vector2(0, 1), new Vector2(1, 1) };

        // メッシュの設定
        ConfigureMesh(laneMesh, vertices, triangles, uvs);

        // レーンの変換行列を作成
        CreateLaneMatrices(laneResult);
    }

    /// <summary>
    /// レーンの頂点データを作成
    /// </summary>
    private Vector3[] CreateLaneVertices(LaneCalculationResult result)
    {
        float halfWidth = visualSettings.laneWidth * 0.5f;
        float halfLength = result.length * 0.5f;

        return new Vector3[]
        {
            new Vector3(-halfWidth, -halfLength, 0),
            new Vector3(halfWidth, -halfLength, 0),
            new Vector3(-halfWidth, halfLength, 0),
            new Vector3(halfWidth, halfLength, 0)
        };
    }

    /// <summary>
    /// メッシュの基本設定
    /// </summary>
    private void ConfigureMesh(Mesh mesh, Vector3[] vertices, int[] triangles, Vector2[] uvs)
    {
        mesh.vertices = vertices;
        mesh.triangles = triangles;
        mesh.uv = uvs;
        mesh.RecalculateNormals();
    }

    /// <summary>
    /// レーンの変換行列を作成
    /// </summary>
    private void CreateLaneMatrices(LaneCalculationResult result)
    {
        laneMatrices.Clear();

        for (int i = 0; i < laneCount; i++)
        {
            float laneXPosition = CalculateLaneXPosition(i);
            Vector3 position = new Vector3(laneXPosition, -visualSettings.cameraHeight, 
                                         result.length * 0.5f + result.nearZ);
            Quaternion rotation = Quaternion.Euler(VERTICAL_ROTATION_ANGLE, 0, 0);
            Matrix4x4 matrix = Matrix4x4.TRS(position, rotation, Vector3.one);
            laneMatrices.Add(matrix);
        }
    }

    /// <summary>
    /// レーンのX位置を計算
    /// </summary>
    private float CalculateLaneXPosition(int laneIndex)
    {
        float totalWidth = visualSettings.laneWidth * (laneCount - 1);
        return -totalWidth * 0.5f + visualSettings.laneWidth * laneIndex;
    }

    /// <summary>
    /// 判定ラインメッシュの作成
    /// </summary>
    private void CreateJudgeLine()
    {
        if (visualSettings == null) return;

        judgeLineMesh = new Mesh();

        // 判定ラインの頂点データを作成
        Vector3[] vertices = CreateJudgeLineVertices();
        int[] triangles = { 0, 2, 1, 2, 3, 1 };
        Vector2[] uvs = { new Vector2(0, 0), new Vector2(1, 0), new Vector2(0, 1), new Vector2(1, 1) };

        // メッシュの設定
        ConfigureMesh(judgeLineMesh, vertices, triangles, uvs);

        // 判定ラインの変換行列を作成
        CreateJudgeLineMatrix();
    }

    /// <summary>
    /// 判定ラインの頂点データを作成
    /// </summary>
    private Vector3[] CreateJudgeLineVertices()
    {
        float totalLaneWidth = visualSettings.laneWidth * laneCount * 0.5f;
        float halfHeight = visualSettings.judgeLineHeight * 0.5f;

        return new Vector3[]
        {
            new Vector3(-totalLaneWidth, -halfHeight, 0),
            new Vector3(totalLaneWidth, -halfHeight, 0),
            new Vector3(-totalLaneWidth, halfHeight, 0),
            new Vector3(totalLaneWidth, halfHeight, 0)
        };
    }

    /// <summary>
    /// 判定ラインの変換行列を作成
    /// </summary>
    private void CreateJudgeLineMatrix()
    {
        LaneCalculationResult result = LaneCalculationUtility.CalculateLane(visualSettings);
        Vector3 position = new Vector3(0, -visualSettings.cameraHeight + JUDGE_LINE_Y_OFFSET, 
                                     visualSettings.judgeLineLength + result.nearZ);
        Quaternion rotation = Quaternion.Euler(VERTICAL_ROTATION_ANGLE, 0, 0);
        judgeLineMatrix = Matrix4x4.TRS(position, rotation, Vector3.one);
    }
    #endregion

    #region Rendering
    /// <summary>
    /// レーンと判定ラインの描画
    /// </summary>
    private void RenderLanes()
    {
        if (laneMatrices.Count > 0 && visualSettings != null)
        {
            // レーンの描画
            for (int i = 0; i < laneMatrices.Count; i++)
            {
                Graphics.DrawMesh(laneMesh, laneMatrices[i], laneMaterials[i], 0);
            }
            
            // 判定ラインの描画
            Graphics.DrawMesh(judgeLineMesh, judgeLineMatrix, visualSettings.judgeLineMaterial, 0);
        }
    }
    #endregion

    #region Event Handling

    /// <summary>
    /// 入力イベントの処理（レーンタップエフェクト）
    /// </summary>
    /// <param name="inputData">入力データ</param>
    public void InputEventHandler(InputData inputData)
    {
        if (visualSettings == null) return;

        int lane = inputData.lane;
        
        // レーン番号の有効性チェック
        if (lane >= 0 && lane < laneMaterials.Count)
        {
            HandleLaneTapEffect(lane, inputData.phase);
        }
    }

    /// <summary>
    /// レーンタップ時のエフェクト処理
    /// </summary>
    /// <param name="laneIndex">レーンインデックス</param>
    /// <param name="phase">入力フェーズ</param>
    private void HandleLaneTapEffect(int laneIndex, InputPhase phase)
    {
        switch (phase)
        {
            // 押下時の処理
            case InputPhase.Pressed:
                laneMaterials[laneIndex].DOColor(tappedMaterial.color, "_Color", TAPPED_ANIMATION_DURATION);
                break;

            // 放した時の処理
            case InputPhase.Released:
                laneMaterials[laneIndex].DOColor(visualSettings.laneMaterial.color, "_Color", TAPPED_ANIMATION_DURATION);
                break;
        }
    }
    #endregion
}