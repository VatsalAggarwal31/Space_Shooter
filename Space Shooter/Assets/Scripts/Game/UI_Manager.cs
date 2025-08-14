using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UI_Manager : MonoBehaviour
{
    [SerializeField]
    public Text _ScoreText;
    [SerializeField]
    public Text _HighScore;
    [SerializeField]
    private Image _LivesImg;
    [SerializeField]
    private Sprite[] _Livessprites;
    private int _Score;
    private int _highScore;
    
    // Start is called before the first frame update
    public void Start()
    {
        _ScoreText.text = "Score: " + 0;
        _highScore = PlayerPrefs.GetInt("HighScore", 0);
        _HighScore.text = "HighScore: " + _highScore;
    }
    
    public void UpdateScore()
    {
        _Score += 10;
       _ScoreText.text = "Your Score: " + _Score;

    }

    public void CheckForHighScore()
    {
        if (_Score > _highScore)
        {
            int _highScore = _Score;
            PlayerPrefs.SetInt("HighScore", _highScore);
            DontDestroyOnLoad(_HighScore);
            _HighScore.text = "HighScore: " + _highScore;  
        }
    }
    public void UpdateLives(int CurrentLives)
    {
        _LivesImg.sprite = _Livessprites[CurrentLives];
    }
}
