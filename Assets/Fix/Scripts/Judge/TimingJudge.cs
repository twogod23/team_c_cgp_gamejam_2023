using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public enum TimingEvaluation
{
    PERFECT,
    GREAT,
    GOOD,
    BAD,
    MISS,
    IGNORE,
    NONE
}

public struct JudgeData
{
    public int lane;
    public TimingEvaluation evaluation;

    public JudgeData(int lane, TimingEvaluation evaluation)
    {
        this.lane = lane;
        this.evaluation = evaluation;
    }
}

public class TimingJudge : MonoBehaviour
{
    [SerializeField] private MonoBehaviour timeSourceObj;
    private ITimeSource timeSource;
    [SerializeField] private NoteTimeGenerator ntg;
    [SerializeField] private GameSetting gs;
    [SerializeField] private UnityEvent<JudgeData> onJudgedEvent = new UnityEvent<JudgeData>();
    private Queue<float>[] noteTimes;

    private void Start()
    {
        if (timeSourceObj != null) timeSource = timeSourceObj.GetComponent<ITimeSource>();

        noteTimes = new Queue<float>[gs.laneCount];
        for (int i = 0; i < gs.laneCount; i++)
        {
            noteTimes[i] = new Queue<float>(ntg.NoteTimes[i]);
        }
    }

    private void Update()
    {
        for (int i = 0; i < gs.laneCount; i++)
        {
            if (noteTimes[i].Count != 0)
            {
                float currentTime = timeSource.Now;
                float timeDiff = currentTime - noteTimes[i].Peek();

                if (timeDiff > gs.missTimingWindow) // ミス判定の時間を過ぎたらキューから削除
                {
                    onJudgedEvent.Invoke(new JudgeData(i, TimingEvaluation.IGNORE));
                    //Debug.Log($"Lane {i}: IGNORE (Time: {noteTimes[i].Peek()}, Current: {currentTime}, Diff: {timeDiff})");
                    noteTimes[i].Dequeue();
                }
            }
        }
    }

    private TimingEvaluation EvaluateTiming(float timeDiff)
    {
        if (timeDiff <= gs.perfectTimingWindow)
            return TimingEvaluation.PERFECT;
        else if (timeDiff <= gs.greatTimingWindow)
            return TimingEvaluation.GREAT;
        else if (timeDiff <= gs.goodTimingWindow)
            return TimingEvaluation.GOOD;
        else if (timeDiff <= gs.badTimingWindow)
            return TimingEvaluation.BAD;
        else if (timeDiff <= gs.missTimingWindow)
            return TimingEvaluation.MISS;
        else
            return TimingEvaluation.NONE;
    }

    public void InputEventHandler(InputData inputData)
    {
        int lane = inputData.lane;

        if (noteTimes[lane].Count != 0 && inputData.phase == InputPhase.Pressed)
        {
            float timeDiff = Mathf.Abs(noteTimes[lane].Peek() - inputData.time);
            TimingEvaluation eval = EvaluateTiming(timeDiff);

            onJudgedEvent.Invoke(new JudgeData(lane, eval));
            if (eval != TimingEvaluation.NONE)
            {
                noteTimes[lane].Dequeue();
            }
        }
    }
}

