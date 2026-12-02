using UnityEngine;

[RequireComponent(typeof(CharacterController))]
[RequireComponent(typeof(CharactersAnimator))]
public class PlayerCharacterController : MonoBehaviour
{
    private const float GroundedStickVelocity = -2f;
    private const float MinForwardSqrMagnitude = 0.001f;
    private const float MinMoveSqrMagnitude = 0.01f;

    [SerializeField] private float _speed = 3f;
    [SerializeField] private float _jumpForce = 5f;
    [SerializeField] private float _rotationSpeed = 10f;
    [SerializeField] private CameraMain _camera;

    private CharactersAnimator _animator;
    private PlayerInput _input;
    private Transform _transform;
    private CharacterController _characterController;
    private Vector3 _velocity;

    private void Awake()
    {
        _transform = transform;
        _characterController = GetComponent<CharacterController>();
        _input = GetComponent<PlayerInput>();
        _animator = GetComponent<CharactersAnimator>();
    }

    private void Update()
    {
        Vector3 moveDirection = GetMoveDirection();

        Rotate();
        TryJump();
        ApplyGravity();
        Move(moveDirection);
        Animate(moveDirection);
    }

    private Vector3 GetMoveDirection()
    {
        return _camera.Forward * _input.Vertical + _camera.Right * _input.Horizontal;
    }

    private void Rotate()
    {
        if (_camera.Forward.sqrMagnitude < MinForwardSqrMagnitude)
            return;

        Quaternion targetRotation = Quaternion.LookRotation(_camera.Forward);
        _transform.rotation = Quaternion.Slerp(_transform.rotation, targetRotation, Time.deltaTime * _rotationSpeed);
    }

    private void TryJump()
    {
        if (_input.IsJumping && _characterController.isGrounded)
        {
            _velocity.y = _jumpForce;
            _animator.TriggerJump();
        }
    }

    private void ApplyGravity()
    {
        if (_characterController.isGrounded && _velocity.y < 0f)
            _velocity.y = GroundedStickVelocity;

        _velocity.y += Physics.gravity.y * Time.deltaTime;
    }

    private void Move(Vector3 moveDirection)
    {
        if (moveDirection.sqrMagnitude > MinMoveSqrMagnitude)
            moveDirection = moveDirection.normalized;

        Vector3 movement = moveDirection * (_speed * Time.deltaTime);
        movement.y = _velocity.y * Time.deltaTime;

        _characterController.Move(movement);
    }

    private void Animate(Vector3 moveDirection)
    {
        bool isMoving = moveDirection.sqrMagnitude > MinMoveSqrMagnitude;
        _animator.TriggerRun(isMoving, _input.Vertical);
    }
}