using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// DSP時間を基準にした時間ソース(仮)
public class DspTimeSource : MonoBehaviour, ITimeSource
{
    private float baseDspTime;

    private void Awake()
    {
        baseDspTime = (float)AudioSettings.dspTime;
    }

    public float Now => (float)AudioSettings.dspTime - baseDspTime;
}
