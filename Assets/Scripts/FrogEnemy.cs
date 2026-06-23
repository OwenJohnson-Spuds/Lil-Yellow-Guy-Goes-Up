using UnityEngine;

public class FrogEnemy : MonoBehaviour
{
    [SerializeField] private float _moveSpeed = 1f;
    
    private Rigidbody2D _rigidbody;
    private BoxCollider2D _boxCollider;
    private SpriteRenderer _spriteRenderer;
    
    void Start()
    {
        _rigidbody = GetComponent<Rigidbody2D>();
        _boxCollider = GetComponent<BoxCollider2D>();
        _spriteRenderer = GetComponent<SpriteRenderer>();
    }
    
    void Update()
    {
        MoveSprite();
    }

    void MoveSprite()
    {
        bool hasRoomToMove = _boxCollider.IsTouchingLayers(LayerMask.GetMask("Ground"));
        
        if (!hasRoomToMove)
        {
            FlipSprite();
        }
        _rigidbody.linearVelocity = new Vector2(_moveSpeed, _rigidbody.linearVelocityY);
    }
    
    void FlipSprite()
    {
        _spriteRenderer.flipX  = !_spriteRenderer.flipX;
        _boxCollider.offset = new Vector2(-_boxCollider.offset.x,_boxCollider.offset.y);
        _moveSpeed *= -1;
    }

    //Event in the frogs death animation
    void DestroyEnemy()
    {
        Destroy(gameObject);
    }
    
}
