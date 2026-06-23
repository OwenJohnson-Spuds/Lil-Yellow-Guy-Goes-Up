using System.Collections;
using UnityEngine;

public class Transitions : MonoBehaviour
{
    [SerializeField] private CanvasGroup _blackScreen; //Canvas group so we can fade away and not block button clicks
    PlayerMovement _playerMovement;
    
    void Start()
    {
        StartCoroutine(SpawnInLevel());
        _playerMovement = FindFirstObjectByType<PlayerMovement>();
    }

    IEnumerator SpawnInLevel()
    {
        _blackScreen.alpha = 1f;
        yield return StartCoroutine(FadeIn()); //fade in from black
        _playerMovement.PlaySpawnAnimation();         //play animation
        yield return new WaitForSeconds(1f);          //wait
        _playerMovement.StartGame();
    }

    IEnumerator FadeIn()
    {
        float time = 0f;
        
        while (time < 2)
        {
            time += Time.deltaTime;
            _blackScreen.alpha = Mathf.Lerp(1f, 0f, time / 2);
            yield return null;
        }

        _blackScreen.alpha = 0f;
    }
}
