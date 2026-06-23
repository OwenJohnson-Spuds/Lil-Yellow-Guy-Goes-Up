using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;


public class GameOver : MonoBehaviour
{
    [SerializeField] private GameObject _gameOverPanel;
    [SerializeField] private GameObject _blur;
    
    private bool _isDead = false;
    

    void Update()
    {
        if (Keyboard.current.spaceKey.wasPressedThisFrame && _isDead)
        {
            SceneManager.LoadScene("Level");
            Time.timeScale = 1;
        }
    }
    
    public void OpenGameOver()
    {
        _gameOverPanel.SetActive(true);
        _isDead = true;
        _blur.SetActive(true);
        Time.timeScale = 0; //pauses movement, animations, etc
    }

    public void OpenShop()
    {
        SceneManager.LoadScene("Shop");
        Time.timeScale = 1;
    }
}

//SceneManager.LoadScene(SceneManager.GetActiveScene().name);