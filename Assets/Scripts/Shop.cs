using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Shop : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI moneyText;
    [SerializeField] private GameObject doubleJumpButton;
    [SerializeField] private GameObject wallJumpButton;
    [SerializeField] private GameObject dashButton;
    
    private int _money;
    private Image _doubleJumpColor;
    private Image _wallJumpColor;
    private Image _dashColor;
    
    SoundEffects _soundEffects;
    
    void Start()
    {
        _soundEffects = FindFirstObjectByType<SoundEffects>();
        _money = PlayerPrefs.GetInt("Money");
        moneyText.text = _money.ToString();
        
        _doubleJumpColor = doubleJumpButton.GetComponent<Image>();
        _wallJumpColor = wallJumpButton.GetComponent<Image>();
        _dashColor = dashButton.GetComponent<Image>();
        
        if (PlayerPrefs.GetInt("DoubleJump") == 1) _doubleJumpColor.color = Color.green;
        if (PlayerPrefs.GetInt("WallJump") == 1) _wallJumpColor.color = Color.green;
        if (PlayerPrefs.GetInt("Dash") == 1) _dashColor.color = Color.green;
    }
    
    private void BuyUpgrade(int cost, string upgrade)
    {
        if (_money >= cost && PlayerPrefs.GetInt(upgrade) == 0)
        {
            _money -= cost;
            moneyText.text = _money.ToString();
            PlayerPrefs.SetInt(upgrade, 1);
            PlayerPrefs.SetInt("Money", _money);
            _soundEffects.PlaySoundEffect(0); //ka-ching sound effect
        }
        else
        {
            _soundEffects.PlaySoundEffect(1); //incorrect sound effect
        }
    }
    
    //buttons
    public void CloseGame()
    {
        Application.Quit();
    }
    
    public void OpenLevelScene()
    {
        SceneManager.LoadScene("Level");
    }

    public void BuyDoubleJump()
    {
        if (_money >= 25)
        {
            _doubleJumpColor.color = Color.green;
        }
        BuyUpgrade(25,"DoubleJump");
    }

    public void BuyWallJump()
    {
        if (_money >= 75)
        {
            _wallJumpColor.color = Color.green;
        }
        BuyUpgrade(75,"WallJump");
    }

    public void BuyDash()
    {
        if (_money >= 150)
        {
            _dashColor.color = Color.green;
        }
        BuyUpgrade(150,"Dash");
    }
}
