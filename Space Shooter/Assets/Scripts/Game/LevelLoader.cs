using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelLoader : MonoBehaviour
{
    public Animator _transtion;
    [SerializeField]
    public float _transtionTime = 1f;


    public void LoadNextLevel()
    {
        StartCoroutine(LoadLevel(SceneManager.GetActiveScene().buildIndex + 1));
    }

    IEnumerator LoadLevel(int levelIndex)
    {
        _transtion.SetTrigger("Start");

        yield return new WaitForSeconds(_transtionTime);

        SceneManager.LoadScene(levelIndex);
    }
}
