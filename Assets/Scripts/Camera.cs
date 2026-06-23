using System.Collections;
using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    private float _highestY;
    private bool _isDead = false;
    
    private PlayerMovement _playerMovement;
    private ScoreManager _scoreManager;
    private GameOver _gameOver;
    private AudioSource _audioSource;

    void Start()
    {
        _playerMovement = FindFirstObjectByType<PlayerMovement>();
        _scoreManager = FindFirstObjectByType<ScoreManager>();
        _gameOver = FindFirstObjectByType<GameOver>();
        _highestY = transform.position.y;
        
        _audioSource = GetComponent<AudioSource>();
    }

    void Update()
    {
        float playerYPos = _playerMovement.GetPlayerYPosition();
            
        if (playerYPos > _highestY) _highestY = playerYPos;

        if (playerYPos < transform.position.y - 2.2f && !_isDead)
        {
            _isDead = true;
            _audioSource.Play();
            _scoreManager.SaveMoney();
            _playerMovement.SetDeath();
            StartCoroutine(OpenGameOver()); //wait 1.5 seconds
        }
        
        transform.position = new Vector3(transform.position.x, _highestY, transform.position.z);
    }

    IEnumerator OpenGameOver()
    {
        yield return new WaitForSeconds(1.5f);
        _gameOver.OpenGameOver();
    }
}