using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class ScoreManager : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _moneyText;
    [SerializeField] private TextMeshProUGUI _distanceText;
    
    private int _money;
    private int _distance;
    
    PlayerMovement _player;
    
    void Start()
    {
        _player = FindFirstObjectByType<PlayerMovement>();
        
        _money = PlayerPrefs.GetInt("Money");
        _moneyText.text = _money.ToString();
        _distanceText.text = _distance.ToString();
    }
    
    void Update()
    {
        if (SceneManager.GetActiveScene().name == "Level") SetDistance();
    }

    public void IncreaseMoney(int amount) //called by Coin
    {
        _money += amount;
        _moneyText.text = _money.ToString();
    }

    private void SetDistance()
    {
        _distance = (int)_player.GetPlayerYPosition();
        _distanceText.text = _distance.ToString();
    }

    public void SaveMoney()
    {
        PlayerPrefs.SetInt("Money", _money);
    }
}