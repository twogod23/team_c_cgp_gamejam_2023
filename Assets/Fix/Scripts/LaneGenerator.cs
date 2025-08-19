using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[ExecuteAlways]
public class LaneGenerator : MonoBehaviour
{
    [SerializeField] private Camera mainCamera;

    [SerializeField] private SpriteRenderer[] laneSprites = new SpriteRenderer[4]; // 4つのレーンオブジェクト
    [SerializeField] private SpriteRenderer judgeLineSprite; // 判定ラインオブジェクト

    [SerializeField] private LaneSetting ls; // レーン設定のScriptableObject

    private void Update()
    {
        if (ls != null)
        {
            SetCamera();
            SetLane();
        }
    }

    private void SetCamera()
    {
        mainCamera.transform.rotation = Quaternion.Euler(ls.cameraAngle, 0, 0);
        mainCamera.fieldOfView = ls.cameraFov;
    }

    private void SetLane()
    {
        LaneCalculationResult result = LaneCalculationUtility.CalculateLane(ls);

        // カメラの高さから、カメラの視線が地面と交わる点までの距離
        float nearZ = result.nearZ;
        float farZ = result.farZ;

        float length = Mathf.Abs(farZ - nearZ);

        // 各レーンオブジェクトの長さとポジションを設定
        for (int i = 0; i < laneSprites.Length; i++)
        {
            if (laneSprites[i] != null)
            {
                // X軸方向に均等配置
                float laneXPosition = (i - 1.5f) * ls.laneWidth; // このマジックナンバーはレーンの数に基づく

                laneSprites[i].transform.position = new Vector3(laneXPosition, -ls.cameraHeight, length / 2 + nearZ);
                laneSprites[i].size = new Vector2(ls.laneWidth, length);
            }
        }

        if (judgeLineSprite != null)
        {
            judgeLineSprite.transform.position = new Vector3(0, -ls.cameraHeight, ls.judgeLinePosition + nearZ);
            judgeLineSprite.size = new Vector2(ls.laneWidth * 4f, ls.judgeLineWidth);
        }
    }
}