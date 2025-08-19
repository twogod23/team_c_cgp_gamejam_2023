using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class Result : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI scoreText;
    [SerializeField] TextMeshProUGUI perfectText;
    [SerializeField] TextMeshProUGUI greatText;
    [SerializeField] TextMeshProUGUI badText;
    [SerializeField] TextMeshProUGUI missText;
    [SerializeField] TextMeshProUGUI highScoreText;

    [SerializeField] private string movescene;

    private ScoreCapture scoreCapture;

    void Start()
    {
        scoreCapture = FindObjectOfType<ScoreCapture>(); 
        if (scoreCapture != null)
        {
            float currentScore = GManager.instance.score;
            float highScore = scoreCapture.GetHighScore();
        }
    }

    private void OnEnable()
    {
        scoreText.text = GManager.instance.score.ToString();
        perfectText.text = GManager.instance.perfect.ToString();
        greatText.text = GManager.instance.great.ToString();
        badText.text = GManager.instance.bad.ToString();
        missText.text = GManager.instance.miss.ToString();

        float currentScore = GManager.instance.score;

        if (scoreCapture != null)
        {
            float highScore = scoreCapture.GetHighScore();
            highScoreText.text = Mathf.Max(highScore, currentScore).ToString();
        }
        else
        {
            highScoreText.text = currentScore.ToString();
        }
    }

    public void Title()
    {
        GManager.instance.perfect = 0;
        GManager.instance.great = 0;
        GManager.instance.bad = 0;
        GManager.instance.miss = 0;
        GManager.instance.maxScore = 0;
        GManager.instance.ratioScore = 0;
        GManager.instance.score = 0;
        GManager.instance.combo = 0;
        SceneManager.LoadScene(movescene);
    }
}