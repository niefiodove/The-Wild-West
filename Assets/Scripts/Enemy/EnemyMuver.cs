using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(EnemyAnimator))]
public class EnemyMuver : MonoBehaviour
{
    private const float RotationSpeedMultiplier = 2f;

    [SerializeField] private float _speed = 3f;
    [SerializeField] private float _stoppingDistance = 1.6f;

    private Transform _target;
    private Rigidbody _rigidbody;
    private EnemyAnimator _animator;
    private bool _isStopped;

    public bool IsInAttackRange { get; private set; }

    private void Awake()
    {
        var player = FindFirstObjectByType<PlayerInput>();

        if (player != null)
            _target = player.transform;

        _rigidbody = GetComponent<Rigidbody>();
        _animator = GetComponent<EnemyAnimator>();
    }

    public void ResetMover()
    {
        _isStopped = false;
        IsInAttackRange = false;
    }

    public void StopMovement()
    {
        _isStopped = true;
        IsInAttackRange = false;
    }

    private void FixedUpdate()
    {
        if (_isStopped || _target == null)
            return;

        Vector3 toTarget = _target.position - _rigidbody.position;
        toTarget.y = 0f;

        float distance = toTarget.magnitude;
        Vector3 direction = toTarget.normalized;

        if (direction != Vector3.zero)
        {
            Quaternion targetRotation = Quaternion.LookRotation(direction);
            _rigidbody.MoveRotation(Quaternion.Slerp(_rigidbody.rotation, targetRotation, _speed * RotationSpeedMultiplier * Time.fixedDeltaTime));
        }

        if (distance <= _stoppingDistance)
        {
            IsInAttackRange = true;
            return;
        }

        IsInAttackRange = false;
        _animator.SetMoving(true);

        Vector3 newPosition = _rigidbody.position + direction * _speed * Time.fixedDeltaTime;
        _rigidbody.MovePosition(newPosition);
    }
}