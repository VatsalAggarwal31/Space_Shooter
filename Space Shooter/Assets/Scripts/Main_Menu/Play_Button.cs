using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
public class Play_Button : MonoBehaviour
{
    private LevelLoader _levelLoader;
    [SerializeField]
    private AudioClip _audio;
    [SerializeField]
    private AudioSource audioSource;
    void Start()
    {
        _levelLoader = GameObject.Find("LevelLoader").GetComponent<LevelLoader>();
        audioSource = GameObject.Find("Canvas").GetComponent<AudioSource>();
    }
    
    public void PlayGame()
    {
        SceneManager.LoadScene(1);
        _levelLoader.LoadNextLevel();
        audioSource.clip = _audio;
        audioSource.Play();
     }
}
 