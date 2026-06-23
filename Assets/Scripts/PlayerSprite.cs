using UnityEngine;

public class PlayerSprite : MonoBehaviour
{
    SpriteRenderer _spriteRenderer;

    void Start()
    {
        _spriteRenderer = GetComponent<SpriteRenderer>();
        _spriteRenderer.enabled = false;
    }
    
    //Anmation Events
    void OpenShop()
    {
        FindFirstObjectByType<GameOver>().OpenGameOver();
    }

    void HideSprite()
    {
        _spriteRenderer.enabled = false;
    }

    void ShowSprite()
    {
        _spriteRenderer.enabled = true;
    }

    void PlaySpawnSound()
    {
        FindFirstObjectByType<SoundEffects>().PlaySoundEffect(4);
    }
}
