using UnityEngine;

public class SoundEffects : MonoBehaviour
{
    [SerializeField] AudioClip[] sounds;
    
    private AudioSource _audioSource;
    void Start()
    {
        _audioSource = GetComponent<AudioSource>();
    }
    
    public void PlaySoundEffect(int index)
    {
        _audioSource.PlayOneShot(sounds[index]);
    }
}
