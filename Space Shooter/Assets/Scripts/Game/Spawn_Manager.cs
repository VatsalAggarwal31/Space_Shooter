using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Spawn_Manager : MonoBehaviour
{
    [SerializeField]
    private GameObject _enemiesPrebab;
    [SerializeField]
    private GameObject _enemiesContainer;

    private bool _stopSpawning = false;
    // Start is called before the first frame update
    void Start()
    {
        StartCoroutine(Spawn_Routine());
    }

    IEnumerator Spawn_Routine()
    {
        while(_stopSpawning == false)
        {
            yield return new WaitForSeconds(1.9f);
            Vector3 posTospawn = new Vector3(Random.Range(-8f, 8f), 7f, 0);
            GameObject new_Enemies = Instantiate(_enemiesPrebab, posTospawn, Quaternion.identity);
            new_Enemies.transform.parent = _enemiesContainer.transform;
            yield return new WaitForSeconds(0.2f);
        }
    }

    public void OnPlayerDeath()
    {
        _stopSpawning = true;
    }


}
