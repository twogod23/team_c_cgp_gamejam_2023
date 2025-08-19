using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GManager : MonoBehaviour
{
    public static GManager instance;

    public float maxScore = 0;//new!!
    public float ratioScore = 0;//new!!

    public int songID = 0;
    public float noteSpeed = 8.0f;

    public bool Start = true;
    public float StartTime = 0f;

    public int combo = 0;
    public int score = 0;

    public int perfect = 0;
    public int great = 0;
    public int bad = 0;
    public int miss = 0;
    public void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(this.gameObject);
        }
        else
        {
            Destroy(this.gameObject);
        }
    }
}
