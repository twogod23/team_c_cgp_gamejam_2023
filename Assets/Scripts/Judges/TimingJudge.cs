using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

#region Enums and Structs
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
#endregion

public class TimingJudge : MonoBehaviour
{
    #region Serialized Fields
    [SerializeField] private MonoBehaviour timeSourceObj;
    [SerializeField] private NoteTimeGenerator ntg;
    [SerializeField] private GameSetting gs;
    [SerializeField] private UnityEvent<JudgeData> onJudgedEvent = new UnityEvent<JudgeData>();
    #endregion

    #region Private Fields
    private Queue<float>[] noteTimes;
    private ITimeSource timeSource;
    #endregion

    #region Unity Lifecycle
    private void Start()
    {
        InitializeTimeSource();
        InitializeNoteTimeQueue();
    }

    private void Update()
    {
        DeleteIgnoredNotes();
    }
    #endregion

    #region Initialization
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
    /// ノートタイムキューの初期化
    /// </summary>
    private void InitializeNoteTimeQueue()
    {
        noteTimes = new Queue<float>[gs.laneCount];
        for (int i = 0; i < gs.laneCount; i++)
        {
            noteTimes[i] = new Queue<float>(ntg.NoteTimes[i]);
        }
    }
    #endregion

    #region Note Management
    /// <summary>
    /// 無視されたノートを削除する
    /// </summary>
    private void DeleteIgnoredNotes()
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
                    noteTimes[i].Dequeue();
                }
            }
        }
    }
    #endregion

    #region Judging Methods
    /// <summary>
    /// ズレに対する評価を返す
    /// </summary>
    /// <param name="timeDiff">判定時間とのズレ</param>
    /// <returns></returns>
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

    /// <summary>
    /// 入力タイミングから判定を行う
    /// </summary>
    /// <param name="inputData"></param>
    public void InputEventHandler(InputData inputData)
    {
        int lane = inputData.lane;

        if (noteTimes[lane].Count != 0 && inputData.phase == InputPhase.Pressed)
        {
            float timeDiff = Mathf.Abs(noteTimes[lane].Peek() - inputData.time);
            TimingEvaluation eval = EvaluateTiming(timeDiff);

            onJudgedEvent.Invoke(new JudgeData(lane, eval));

            // テキトー押しを除外する
            if (eval != TimingEvaluation.NONE)
            {
                noteTimes[lane].Dequeue();
            }
        }
    }
    #endregion
}

