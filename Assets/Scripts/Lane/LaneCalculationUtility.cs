using UnityEngine;


/// <summary>
/// レーン計算の結果を格納する構造体
/// </summary>
public struct LaneCalculationResult
{
    public float length;
    public float nearZ;
    public float farZ;
}

/// <summary>
/// レーン計算のユーティリティクラス
/// </summary>
public static class LaneCalculationUtility
{
    /// <summary>
    /// レーンの位置とスケールを計算する
    /// </summary>
    public static LaneCalculationResult CalculateLane(VisualSetting ls)
    {
        // カメラの設定に基づいてレーンの長さを計算
        float cameraAngleRad = ls.cameraAngle * Mathf.Deg2Rad;
        float cameraFovRad = ls.cameraFov * Mathf.Deg2Rad;

        // カメラの高さから、カメラの視線が地面と交わる点までの距離
        float nearZ = ls.cameraHeight / Mathf.Tan(cameraAngleRad + cameraFovRad / 2);
        float farZ = ls.cameraHeight / Mathf.Tan(cameraAngleRad - cameraFovRad / 2);

        float length = Mathf.Abs(farZ - nearZ);

        return new LaneCalculationResult
        {
            length = length,
            nearZ = nearZ,
            farZ = farZ,
        };
    }
}