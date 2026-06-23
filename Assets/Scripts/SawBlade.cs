using UnityEngine;

public class SawBlade : MonoBehaviour
{
    [SerializeField] private Vector2 _point1;
    [SerializeField] private Vector2 _point2;
    [SerializeField] private float  _moveSpeed; 
    
    private Vector2 _position;
    private Vector2 _target;
    
    private PlayerMovement _playerMovement;
    
    void Start()
    {
        _playerMovement = FindFirstObjectByType<PlayerMovement>();
        _target = _point1;
    }
    
    void Update()
    {
        Vector2 worldTarget = (Vector2)transform.parent.position + _target;
        transform.position = Vector2.MoveTowards(transform.position, worldTarget, _moveSpeed * Time.deltaTime);

        if ((Vector2)transform.position == worldTarget)
        {
            if (_target == _point1) _target = _point2;
            else _target = _point1;
        }
    }

    void OnCollisionEnter2D(Collision2D other)
    {
        if (other.gameObject.CompareTag("Player") && !_playerMovement.GetDeath())
        {
            FindFirstObjectByType<PlayerMovement>().PlayerDeath();
        }
    }
}