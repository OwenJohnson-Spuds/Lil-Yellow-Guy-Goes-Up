using UnityEngine;

public class Coin : MonoBehaviour
{
    ScoreManager _scoreManager;
    AudioSource _audioSource;
    
    void Start()
    {
        _scoreManager = FindFirstObjectByType<ScoreManager>();
        _audioSource = GetComponent<AudioSource>();
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            GetComponent<CircleCollider2D>().enabled = false; //invisible
            GetComponent<SpriteRenderer>().enabled = false;   //no hit box
            _audioSource.Play();                              //play sound
            Destroy(gameObject, _audioSource.clip.length);    //destroy when sound ends
            _scoreManager.IncreaseMoney(1);            //otherwise, no sound or object doesn't disappear
        }
    }
}
