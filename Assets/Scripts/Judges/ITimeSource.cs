using System;

public interface ITimeSource
{
    // 判定に用いる現在時刻（秒）
    float Now { get; }
}
