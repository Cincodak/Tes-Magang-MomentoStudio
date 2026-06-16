using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(PlayerInput))]
public class MainInput : MonoBehaviour
{
    Vector2 _isMoving;
    bool _isInteraction;

    MainController _movement;

    void Start()
    {
        _movement = GetComponent<MainController>();
    }

    void FixedUpdate()
    {
        _movement.Move(_isMoving);
    }

    private void OnMove(InputValue value)
    {
        _isMoving = value.Get<Vector2>();

        if (_isMoving.x < 0) transform.rotation = Quaternion.Euler(0, 270, 0);
        else if (_isMoving.x > 0) transform.rotation = Quaternion.Euler(0, 90, 0);
    }

    private void OnInteraction(InputValue value)
    {
        _isInteraction = value.isPressed;
    }
}
