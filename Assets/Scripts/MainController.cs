using UnityEngine;

public class MainController : MonoBehaviour
{
    [SerializeField, Range(1, 10)] float _speed;
    [SerializeField, Range(1, 10)] int _maxRightDirection;
    [SerializeField, Range(-1, -10)] int _maxLeftDirection;
    public float _jumpForce;
    bool _canJump;

    Rigidbody _rb;
    Animator _animator;

    void Start()
    {
        _rb = GetComponent<Rigidbody>();
        _animator = GetComponent<Animator>();
    }

    public void Move(Vector2 KeyMovement)
    {
        Animation(KeyMovement);

        if (!IsGrounded()) return;

        if (_rb.velocity.x > _maxLeftDirection && _rb.velocity.x < _maxRightDirection)
            _rb.velocity += new Vector3(KeyMovement.x, 0, 0) * _speed; //for movement

        Jump(KeyMovement.y);
    }

    private void Jump(float KeyMovement)
    {
        _rb.velocity += new Vector3(0, KeyMovement * _jumpForce, 0); //for jump
    }

    private bool IsGrounded()
    {
        if (_rb.velocity.y == 0) _canJump = true;
        else _canJump = false;

        return _canJump;
    }

    private void Animation(Vector2 Movement)
    {
        bool moved;

        if (Movement == Vector2.zero) moved = false;
        else moved = true;

        _animator.SetBool("Horizontal", moved);
        _animator.SetBool("Vertical", _canJump);
    }
}