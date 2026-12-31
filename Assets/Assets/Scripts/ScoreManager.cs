using UnityEngine;
using UnityEngine.UI;

public class ScoreManager : MonoBehaviour
{
    public Text textScore;
    public int score;
    public int fases;

    void Start()
    {
        resetScore();
    }

    public void updateScore()
    {
        fases++;
        score = score + fases;
        textScore.text = score.ToString();
    }

    public void resetScore()
    {
        fases = 0;
        score = 0;
        textScore.text = score.ToString();
    }
}
