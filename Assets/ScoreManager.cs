using UnityEngine;
using TMPro;

public class ScoreManager : MonoBehaviour
{
    public int score = 0;
    public TMP_Text TextScore;
    //  This just sets up the score to begin with, so the default value is overwritten.
    void Start()
    {
        UpdateScore();
    }
    //  Updates the value in "score", derrived from an int called "points" which will eventually be created in component 4.
    public void AddScore(int points)
    {
        score += points;
        UpdateScore();
    }
    // Visually updates the score for player clarity.
    void UpdateScore()
    {
        TextScore.text = "" + score;
    }
}
