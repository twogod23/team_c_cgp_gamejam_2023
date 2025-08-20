using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NotesSpawner : MonoBehaviour
{
    [SerializeField] private int laneIndex;
    [SerializeField] private LaneSetting ls;
    [SerializeField] private NoteTimeGenerator ntg;
    [SerializeField] private Material noteMaterial;

    private Queue<double> judgeTimings;
    private double currentTime;
    private Mesh noteMesh;
    private List<Matrix4x4> noteMatrices = new List<Matrix4x4>();

    private void Start()
    {
        //judgeTimings = ntg.NoteTimes[laneIndex];
        CreateNoteMesh();

        // テスト用：複数のノーツを配置
        CreateTestNotes();
    }

    private void Update()
    {
        currentTime = AudioSettings.dspTime;
        RenderNotes();
    }

    private void CreateNoteMesh()
    {
        noteMesh = new Mesh();

        Vector3[] vertices = new Vector3[]
        {
            new Vector3(-0.5f, -0.5f, 0),
            new Vector3(0.5f, -0.5f, 0),
            new Vector3(-0.5f, 0.5f, 0),
            new Vector3(0.5f, 0.5f, 0)
        };

        int[] triangles = new int[] { 0, 2, 1, 2, 3, 1 };
        Vector2[] uvs = new Vector2[] { new Vector2(0, 0), new Vector2(1, 0), new Vector2(0, 1), new Vector2(1, 1) };

        noteMesh.vertices = vertices;
        noteMesh.triangles = triangles;
        noteMesh.uv = uvs;
        noteMesh.RecalculateNormals();
    }
    
    // テスト用：複数のノーツを作成
    private void CreateTestNotes()
    {
        noteMatrices.Clear();
        
        // 5つのノーツを異なる位置に配置
        for (int i = 0; i < 5; i++)
        {
            Vector3 position = new Vector3(0, 0, i * 2); // Z軸に沿って配置
            Quaternion rotation = Quaternion.identity;    // 回転なし
            Vector3 scale = Vector3.one;                  // スケール1倍
            
            // Matrix4x4.TRS = Translation(位置) + Rotation(回転) + Scale(スケール)
            Matrix4x4 matrix = Matrix4x4.TRS(position, rotation, scale);
            noteMatrices.Add(matrix);
        }
    }
    
    private void RenderNotes()
    {
        if (noteMatrices.Count > 0)
        {
            // 複数のノーツを一度に描画
            Graphics.DrawMeshInstanced(noteMesh, 0, noteMaterial, noteMatrices);
        }
    }
}

