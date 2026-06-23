using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private float _moveSpeed = 2.5f;
    [SerializeField] private float _jumpSpeed = 5f;
    
    private Vector2 _moveInput;
    private Vector2 _deathPosition;
    private bool _isDead = true;
    private bool _hasDoubleJump;
    private int _bonusJump = 1;
    private bool _hasWallJump;
    private float _wallJumpTimer;
    private bool _hasDash;
    private float _dashTimer;
    
    private AudioSource _music;
    private Rigidbody2D _rigidbody;
    private Animator _animator;
    private BoxCollider2D _footCollider;
    private CircleCollider2D _bodyCollider; 
    
    private ScoreManager _scoreManager;
    private SoundEffects _soundEffects;
    
    void Start()
    {
        _scoreManager = FindFirstObjectByType<ScoreManager>();
        _soundEffects = FindFirstObjectByType<SoundEffects>();
        
        _music = GameObject.Find("Music").GetComponent<AudioSource>();
        _rigidbody = GetComponent<Rigidbody2D>();
        _animator = GetComponentInChildren<Animator>();
        _footCollider = GetComponent<BoxCollider2D>();
        _bodyCollider = GetComponent<CircleCollider2D>();
        
        _soundEffects.PlaySoundEffect(3);
        if (PlayerPrefs.GetInt("DoubleJump") == 1) _hasDoubleJump = true;
        if (PlayerPrefs.GetInt("WallJump") == 1) _hasWallJump = true;
        if (PlayerPrefs.GetInt("Dash") == 1) _hasDash = true;
    }
    
    void Update()
    {
        if (_isDead) _rigidbody.position = _deathPosition;
        
        else
        {
            if (_wallJumpTimer <= 0) Run();
            else _wallJumpTimer -= Time.deltaTime;
            FlipSprite();
            if (_hasWallJump) WallSlide();
            if (_dashTimer > 0) _dashTimer -= Time.deltaTime;
        }
    }
    
    void Run()
    {
        if (_dashTimer > 0) return; //currently dashing, dont move
        Vector2 playerVelocity = new Vector2(_moveInput.x * _moveSpeed, _rigidbody.linearVelocityY);
        _rigidbody.linearVelocity = playerVelocity;
    }
    
    void FlipSprite()
    {
        bool hasHorizontalSpeed = Mathf.Abs(_rigidbody.linearVelocityX) > Mathf.Epsilon; //epsilon = 0.000001
        
        _animator.SetBool("isRunning", hasHorizontalSpeed); 
        
        if (hasHorizontalSpeed)
        {
            transform.localScale = new Vector2(Mathf.Sign(_rigidbody.linearVelocityX), 1f);
        }
    }

    void WallSlide()
    {
        if (_bodyCollider.IsTouchingLayers(LayerMask.GetMask("Edge")) &&
            !_footCollider.IsTouchingLayers(LayerMask.GetMask("Ground")))
        {
            _animator.SetBool("isWallSliding", true);
            if (_rigidbody.linearVelocity.y < 0) _rigidbody.gravityScale = 0.3f;
        }
        else
        {
            _rigidbody.gravityScale = 1f;
            _animator.SetBool("isWallSliding", false);
        }
    }
    
    void OnCollisionEnter2D(Collision2D other)
    {
        if (_isDead) return;
        
        if (_footCollider.IsTouchingLayers(LayerMask.GetMask("Enemy")))
        {
            _rigidbody.linearVelocity = new Vector2(_rigidbody.linearVelocity.x, 2.5f);
            other.gameObject.GetComponent<Animator>().SetTrigger("death"); //enemy death
            _soundEffects.PlaySoundEffect(2); //retro hurt sound
            //maybe coins / points?
        }
        
        if (_bodyCollider.IsTouchingLayers(LayerMask.GetMask("Enemy")))
        {
            PlayerDeath();
        }

        //regain double jump if it is unlocked
        if (_footCollider.IsTouchingLayers(LayerMask.GetMask("Ground")) && _hasDoubleJump)
        {
            _bonusJump = 1;
        }
    }
    
    public float GetPlayerYPosition()
    {
        return transform.position.y;
    }

    public void PlaySpawnAnimation()
    {
        _animator.SetTrigger("spawn");
    }

    public void StartGame()
    {
        _isDead = false;
        _music.Play();
    }

    public void SetDeath()
    {
        _isDead = true;
    }

    public bool GetDeath()
    {
        return _isDead;
    }

    public void PlayerDeath()
    {
        _scoreManager.SaveMoney();
        _isDead = true;
        _rigidbody.linearVelocity = Vector2.zero;
        _rigidbody.gravityScale = 0f;
        _deathPosition = _rigidbody.position;
        _soundEffects.PlaySoundEffect(0); // disappearing sound (drop sound)
        _animator.SetTrigger("death"); //player death, shop is opened in the animation
    }
    
    //Input Values
    void OnMove(InputValue value) 
    {
        _moveInput = value.Get<Vector2>();
    }
    
    void OnJump(InputValue value) //space key
    {
        if (!value.isPressed) return;
        
        //wall jump
        if (_bodyCollider.IsTouchingLayers(LayerMask.GetMask("Edge")) &&    //body is touching wall
            !_footCollider.IsTouchingLayers(LayerMask.GetMask("Ground")) && //feet are not touching ground
            _hasWallJump)
        {
            float jumpDirection = -Mathf.Sign(transform.localScale.x);
            _rigidbody.linearVelocity = new Vector2(_moveSpeed * jumpDirection, _jumpSpeed * .85f);
            _wallJumpTimer = 0.35f;
            _soundEffects.PlaySoundEffect(1); //retro jump sound
        }
        
        //normal jump
        else if (_footCollider.IsTouchingLayers(LayerMask.GetMask("Ground")))
        {
            _rigidbody.linearVelocity += new Vector2(0f, _jumpSpeed);
            _soundEffects.PlaySoundEffect(1); //retro jump sound
        }
        
        //double jump
        else if (_bonusJump == 1 && _hasDoubleJump)
        {
            _bonusJump = 0;
            _rigidbody.linearVelocity = new Vector2(_rigidbody.linearVelocity.x, _jumpSpeed * .9f);
            _soundEffects.PlaySoundEffect(1); //retro jump sound
        }
    }

    void OnSprint(InputValue value) //shift key
    {
        if (!value.isPressed || _isDead || !_hasDash || _dashTimer > 0) return;
        
        _animator.SetTrigger("dash");
        _dashTimer = 0.3f;
        float dashDirection = Mathf.Sign(transform.localScale.x);
        _rigidbody.linearVelocity = new Vector2(_moveSpeed * 2 * dashDirection, 0f);
    }
}
