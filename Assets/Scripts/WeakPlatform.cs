using UnityEngine;

public class WeakPlatform : MonoBehaviour
{
    private BoxCollider2D _hitbox;
    private Animator _animator;
    
    void Start()
    {
        _hitbox = gameObject.GetComponent<BoxCollider2D>();
        _animator = GetComponent<Animator>();
    }

    void OnCollisionEnter2D(Collision2D other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            _animator.SetTrigger("break");
        }
    }

    //called in animation
    void RemoveHitBox()
    {
        _hitbox.enabled = false;
    }

    void DestroyPlatform()
    {
        Destroy(gameObject);
    }
}
