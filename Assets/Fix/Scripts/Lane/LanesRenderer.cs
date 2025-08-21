using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;

[ExecuteAlways]
public class LanesRenderer : MonoBehaviour
{
    [SerializeField] private Camera mainCamera;
    [SerializeField] private VisualSetting vs;
    [SerializeField] private int laneCount;

    private Mesh laneMesh;
    private Mesh judgeLineMesh;
    private List<Matrix4x4> laneMatrices = new List<Matrix4x4>();
    private Matrix4x4 judgeLineMatrix;

    private void Start()
    {
        RefreshRenderSettings();
    }

    private void Update()
    {
        RenderLanes();
    }

    private void SetCamera()
    {
        mainCamera.transform.rotation = Quaternion.Euler(vs.cameraAngle, 0, 0);
        mainCamera.fieldOfView = vs.cameraFov;
    }

    private void CreateLane()
    {
        laneMesh = new Mesh();

        LaneCalculationResult r = LaneCalculationUtility.CalculateLane(vs);

        Vector3[] vertices = new Vector3[]
        {
            new Vector3(-vs.laneWidth/2, -r.length/2, 0),
            new Vector3(vs.laneWidth/2, -r.length/2, 0),
            new Vector3(-vs.laneWidth/2, r.length/2, 0),
            new Vector3(vs.laneWidth/2, r.length/2, 0)
        };

        int[] triangles = new int[] { 0, 2, 1, 2, 3, 1 };
        Vector2[] uvs = new Vector2[] { new Vector2(0, 0), new Vector2(1, 0), new Vector2(0, 1), new Vector2(1, 1) };

        laneMesh.vertices = vertices;
        laneMesh.triangles = triangles;
        laneMesh.uv = uvs;
        laneMesh.RecalculateNormals();

        laneMatrices.Clear();

        for (int i = 0; i < laneCount; i++)
        {
            float laneXPosition = -vs.laneWidth * 0.5f * (laneCount - 1) + vs.laneWidth * i; // レーンの幅を基にX位置を設定
            Vector3 position = new Vector3(laneXPosition, -vs.cameraHeight, r.length / 2 + r.nearZ);
            Quaternion rotation = Quaternion.Euler(90, 0, 0);
            Matrix4x4 matrix = Matrix4x4.TRS(position, rotation, Vector3.one);
            laneMatrices.Add(matrix);
        }
    }

    private void CreateJudgeLine()
    {
        judgeLineMesh = new Mesh();

        Vector3[] vertices = new Vector3[]
        {
            new Vector3(-vs.laneWidth * 0.5f * laneCount, -vs.judgeLineHeight / 2, 0),
            new Vector3(vs.laneWidth * 0.5f * laneCount, -vs.judgeLineHeight / 2, 0),
            new Vector3(-vs.laneWidth * 0.5f * laneCount, vs.judgeLineHeight / 2, 0),
            new Vector3(vs.laneWidth * 0.5f * laneCount, vs.judgeLineHeight / 2, 0)
        };

        int[] triangles = new int[] { 0, 2, 1, 2, 3, 1 };
        Vector2[] uvs = new Vector2[] { new Vector2(0, 0), new Vector2(1, 0), new Vector2(0, 1), new Vector2(1, 1) };

        judgeLineMesh.vertices = vertices;
        judgeLineMesh.triangles = triangles;
        judgeLineMesh.uv = uvs;
        judgeLineMesh.RecalculateNormals();

        Vector3 position = new Vector3(0, -vs.cameraHeight + 0.001f, vs.judgeLineLength + LaneCalculationUtility.CalculateLane(vs).nearZ);
        Quaternion rotation = Quaternion.Euler(90, 0, 0);

        judgeLineMatrix = Matrix4x4.TRS(position, rotation, Vector3.one);
    }

    private void RenderLanes()
    {
        if (laneMatrices.Count > 0)
        {
            Graphics.DrawMeshInstanced(laneMesh, 0, vs.laneMaterial, laneMatrices);
            Graphics.DrawMesh(judgeLineMesh, judgeLineMatrix, vs.judgeLineMaterial, 0);
        }
    }

    public void RefreshRenderSettings()
    {
        if (vs != null)
        {
            CreateLane();
            CreateJudgeLine();
            SetCamera();
        }
    }
}

#if UNITY_EDITOR
[CustomEditor(typeof(LanesRenderer))]
public class LanesRendererEditor : Editor
{
    public override void OnInspectorGUI()
    {
        base.OnInspectorGUI();

        LanesRenderer lanesRenderer = (LanesRenderer)target;
        if (GUILayout.Button("Refresh"))
        {
            lanesRenderer.RefreshRenderSettings();
        }
    }
}
#endif