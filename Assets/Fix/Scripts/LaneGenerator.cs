using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LaneGenerator : MonoBehaviour
{
    [SerializeField] private Camera mainCamera;
    [SerializeField, Range(45.01f, 90f)] private float cameraAngle;
    [SerializeField, Range(0.01f, 90f)] private float cameraFov;
    [SerializeField] private float cameraHeight;
    
    [Header("Lane Settings")]
    [SerializeField] private GameObject[] laneObjects = new GameObject[4]; // 4つのレーンオブジェクト
    [SerializeField] private float laneWidth = 1f; // レーンの幅
    private float length;
    public float Length => length;

    private void OnValidate()
    {
        SetCamera();
        SetLane();
    }

    private void Start()
    {
        SetCamera();
        SetLane();
    }

    private void SetCamera()
    {
        mainCamera.transform.rotation = Quaternion.Euler(cameraAngle, 0, 0);
        mainCamera.fieldOfView = cameraFov;
    }

    private void SetLane()
    {
        // カメラの設定に基づいてレーンの長さを計算
        float cameraAngleRad = cameraAngle * Mathf.Deg2Rad;
        float cameraFovRad = cameraFov * Mathf.Deg2Rad;

        // カメラの高さから、カメラの視線が地面と交わる点までの距離
        float nearZ = cameraHeight / Mathf.Tan(cameraAngleRad + cameraFovRad / 2);
        float farZ  = cameraHeight / Mathf.Tan(cameraAngleRad - cameraFovRad / 2);

        length = Mathf.Abs(farZ - nearZ);
        
        // 各レーンオブジェクトの長さとポジションを設定
        for (int i = 0; i < laneObjects.Length; i++)
        {
            if (laneObjects[i] != null)
            {
                // X軸方向に均等配置
                float laneXPosition = (i - 1.5f) * laneWidth; // 4レーンを中央に配置

                laneObjects[i].transform.position = new Vector3(laneXPosition, -cameraHeight, length / 2 + nearZ);
                laneObjects[i].transform.localScale = new Vector3(laneWidth, 0.1f, length);
            }
        }
    }
}