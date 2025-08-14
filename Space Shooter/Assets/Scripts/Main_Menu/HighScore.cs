using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class HighScore : MonoBehaviour
{
    [SerializeField]
    private int _highScore;
    [SerializeField]
    private Text _HighScore;

    // Start is called before the first frame update
    void Start()
    {

        _highScore = PlayerPrefs.GetInt("HighScore", 0);
       
    }
    

    // Update is called once per frame
    void Update()
    {
        _HighScore.text = "HighScore: " + _highScore;
    }
}
