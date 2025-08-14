using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Security.Cryptography;

public class Player : MonoBehaviour
{
    [SerializeField]
    private float _speed = 8;

    [SerializeField]
    private GameObject _LaserPrefab;

    [SerializeField]
    private float _fireRate = 0.65f;

    [SerializeField]
    private float _nextFire = -1.0f;

    [SerializeField]
    static private int _Lives = 3;

    [SerializeField]
    private int _Score = 0;

    [SerializeField]
    private AudioClip _laserSoundClip;

    [SerializeField]
    private Joystick Joystick;

    private Animator _AnimPlayer;

    private AudioSource audioSource;

    private LevelLoader _EndMenu;

    private Spawn_Manager _SpawnManager;

    private UI_Manager _uiManager;




    // Start is called before the first frame update
    void Start()
    {
        //assigning position to the player
        transform.position = new Vector3(0, -2.8f, 0);
        _SpawnManager = GameObject.Find("Spawn_Manager").GetComponent<Spawn_Manager>();
        _uiManager = GameObject.Find("Canvas").GetComponent<UI_Manager>();
        audioSource = GetComponent<AudioSource>();

        if (_SpawnManager == null)
        {
            Debug.LogError("The SpawnManager is NULL.");
        }

        if (_uiManager == null)
        {
            Debug.LogError("The UI_Manager is NULL.");
        }

        if (audioSource == null)
        {
            Debug.LogError("The Laser Sound is NULL.");
        }

        else
        {
            audioSource.clip = _laserSoundClip;
        }

        _EndMenu = GameObject.Find("LevelLoader").GetComponent<LevelLoader>();
        _AnimPlayer = GetComponent<Animator>();

    }

    // Update is called once per frame
    void Update()
    {
        CalculateMovement();

        if (Time.time > _nextFire)
            { 
                ShootLaser(); 
            }
       
    }

    void CalculateMovement()
    {
        float Horizontal_Input = Joystick.Horizontal;
        float Vertical_Input = Joystick.Vertical;

        transform.Translate(Vector3.right * _speed * Horizontal_Input * Time.deltaTime);
        transform.Translate(Vector3.up * _speed * Vertical_Input * Time.deltaTime);

        if (transform.position.y >= -1.2f)
        {
            transform.position = new Vector3(transform.position.x, -1.2f, 0);
        }
        else if (transform.position.y <= -3.9f)
        {
            transform.position = new Vector3(transform.position.x, -3.9f, 0);
        }


        if (transform.position.x >= 11.3f)
        {
            transform.position = new Vector3(-11.3f, transform.position.y, 0);
        }
        else if (transform.position.x <= -11.3f)
        {
            transform.position = new Vector3(11.3f, transform.position.y, 0);
        }
    }
    void ShootLaser()
    {
        {
            _nextFire = Time.time + _fireRate;
            Instantiate(_LaserPrefab, transform.position + new Vector3(0, 2.2f, 0), Quaternion.identity);
            audioSource.Play();
        }
    }

    public void Damage()
    {
        _Lives -= 1;
        _uiManager.UpdateLives(_Lives);

        if (_Lives == 2)
        {
            _AnimPlayer.SetTrigger("OnPlayerHit");
        }

        if (_Lives == 1)
        {
            _AnimPlayer.SetTrigger("OnPlayerHit2");
        }


        if (_Lives == 0)
        {
            _AnimPlayer.SetTrigger("OnPlayerHit3");
            Destroy(this.gameObject);
            _SpawnManager.OnPlayerDeath();
            SceneManager.LoadScene(2);
            _uiManager.CheckForHighScore();
            _EndMenu.LoadNextLevel();
            _Lives = 3;
        }
    }

    public void AddScore()
    {
        _uiManager.UpdateScore();
    }



}
