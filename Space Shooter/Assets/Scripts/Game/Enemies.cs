using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemies : MonoBehaviour
{
    [SerializeField]
    private float _Speed = 3.5f;
    private Player _player;
    private Animator _Anim;
    // Start is called before the first frame update
    void Start()
    {
        transform.position = new Vector3(Random.Range(-8f, 8f), 5.7f, 0);
        _player = GameObject.Find("Player").GetComponent<Player>();
        if (_player == null)
        {
            Debug.LogError("PLayer Component is NULL.");
        }

        _Anim = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        transform.Translate(Vector3.down * _Speed * Time.deltaTime);

        if (transform.position.y <= -8f)
        {
            transform.position = new Vector3(Random.Range(-9.25f, 9.25f), 5.7f, 0);
        }
    }

    public void OnTriggerEnter2D(Collider2D other)
    {
        if (other.tag == "Laser")
        {
            Destroy(other.gameObject);           
            _Anim.SetTrigger("OnEnemyDeath");
            _Speed = 0f;
            Destroy(GetComponent<Collider2D>());
            Destroy(this.gameObject, 2.28f);
            if (_player != null)
            {
                _player.AddScore();
            }
            
        }

        if (other.tag == "Player")
        {
            other.transform.GetComponent<Player>().Damage();     
            
            _Anim.SetTrigger("OnEnemyDeath");
            _Speed = 0f;
            Destroy(this.gameObject, 2.28f);

        }
    }
}
