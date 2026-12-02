using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(EnemyAnimator))]
public class RangedBossAI : MonoBehaviour
{
    private const int LaserStartPointIndex = 0;
    private const int LaserEndPointIndex = 1;
    private const int ClockwiseDirection = 1;
    private const int CounterClockwiseDirection = -1;

    private const float RotationSpeedMultiplier = 2f;
    private const float DefaultMuzzleHeight = 0.9f;
    private const float TargetCenterHeight = 1f;
    private const float LaserExtraRange = 10f;
    private const float MinOrbitRadius = 2f;
    private const float HalfChance = 0.5f;
    private const float MaxRadialClamp = 1f;
    private const float RadialCorrectionWeight = 0.6f;
    private const float SideJumpMultiplier = 0.5f;
    private const float EvadeJumpDuration = 0.7f;
    private const float GroundedVerticalVelocityThreshold = 0.1f;

    private enum BossState
    {
        Approach,
        ShootingSequence,
        Orbit,
        EvadeJump
    }

    [Header("Movement & Distances")]
    [SerializeField] private float _moveSpeed = 5.5f;
    [SerializeField] private float _shootDistance = 12f;

    [Header("Orbit Settings")]
    [SerializeField] private float _orbitRadiusVariance = 3f;
    [SerializeField] private float _orbitDuration = 3.5f;

    [Header("Shooting & Aiming Settings")]
    [SerializeField] private float _damage = 15f;
    [SerializeField] private float _aimYawOffset = -75f;
    [SerializeField] private float _aimRotateSpeed = 12f;
    [SerializeField] private float _laserStartDelay = 0.35f;
    [SerializeField] private Transform _muzzlePoint;
    [SerializeField] private ParticleSystem _muzzleParticle;
    [SerializeField] private ParticleSystem _hitParticle;
    [SerializeField] private LineRenderer _aimLaserLine;
    [SerializeField] private LayerMask _playerLayer;

    [Header("Evade Jump Settings")]
    [SerializeField] private float _aimEvadeDelay = 0.6f;
    [SerializeField] private float _jumpUpForce = 7f;
    [SerializeField] private float _jumpBackForce = 8f;
    [SerializeField] private float _evadeCooldown = 3f;

    private Transform _target;
    private Rigidbody _rigidbody;
    private EnemyAnimator _animator;

    private BossState _currentState;
    private bool _isStopped;
    private bool _isAimedAt;
    private float _aimTimer;
    private float _nextEvadeTime;
    private float _stateTimer;
    private float _currentOrbitRadius;
    private int _orbitDirection = ClockwiseDirection;

    private Quaternion _targetAimRotation;
    private Vector3 _lockedShootOrigin;
    private Vector3 _lockedShootDirection;
    private bool _isLaserActive;
    private Coroutine _laserDelayCoroutine;

    private float TotalShotRange => _shootDistance + LaserExtraRange;

    private void Awake()
    {
        var player = FindFirstObjectByType<PlayerInput>();

        if (player != null)
            _target = player.transform;

        _rigidbody = GetComponent<Rigidbody>();
        _animator = GetComponent<EnemyAnimator>();

        if (_aimLaserLine != null)
            _aimLaserLine.enabled = false;
    }

    private void Update()
    {
        if (_isStopped || _target == null)
            return;

        if (_isAimedAt && _currentState != BossState.EvadeJump && _currentState != BossState.ShootingSequence && Time.time >= _nextEvadeTime)
        {
            _aimTimer += Time.deltaTime;

            if (_aimTimer >= _aimEvadeDelay)
                PerformEvadeJump();
        }
    }
    private void LateUpdate()
    {
        if (_isLaserActive && _aimLaserLine != null && _muzzlePoint != null)
            _aimLaserLine.SetPosition(LaserStartPointIndex, _muzzlePoint.position);
    }

    private void FixedUpdate()
    {
        if (_isStopped || _target == null)
            return;

        Vector3 toPlayer = _target.position - _rigidbody.position;
        Vector3 flatToPlayer = new Vector3(toPlayer.x, 0f, toPlayer.z);
        float distanceToPlayer = flatToPlayer.magnitude;
        Vector3 dirToPlayer = flatToPlayer.normalized;

        if (_currentState == BossState.ShootingSequence)
        {
            _rigidbody.MoveRotation(Quaternion.Slerp(_rigidbody.rotation, _targetAimRotation, _aimRotateSpeed * Time.fixedDeltaTime));
        }
        else if (dirToPlayer != Vector3.zero)
        {
            Quaternion targetRot = Quaternion.LookRotation(dirToPlayer);
            _rigidbody.MoveRotation(Quaternion.Slerp(_rigidbody.rotation, targetRot, _moveSpeed * RotationSpeedMultiplier * Time.fixedDeltaTime));
        }

        switch (_currentState)
        {
            case BossState.Approach:
                HandleApproach(dirToPlayer, distanceToPlayer);
                break;

            case BossState.ShootingSequence:
                _animator.SetMoving(false);
                break;

            case BossState.Orbit:
                HandleOrbit(dirToPlayer, distanceToPlayer);
                break;

            case BossState.EvadeJump:
                HandleEvadeJump();
                break;
        }
    }

    public void ResetAI()
    {
        _isStopped = false;
        _isAimedAt = false;
        _isLaserActive = false;
        _aimTimer = 0f;
        _currentState = BossState.Approach;

        if (_laserDelayCoroutine != null)
            StopCoroutine(_laserDelayCoroutine);

        if (_aimLaserLine != null)
            _aimLaserLine.enabled = false;
    }

    public void StopAI()
    {
        _isStopped = true;
        _isLaserActive = false;
        _animator.SetMoving(false);

        if (_laserDelayCoroutine != null)
            StopCoroutine(_laserDelayCoroutine);

        if (_aimLaserLine != null)
            _aimLaserLine.enabled = false;
    }

    public void SetAimedAt(bool isAimed)
    {
        _isAimedAt = isAimed;

        if (!isAimed)
            _aimTimer = 0f;
    }

    public void ExecuteLockedShot()
    {
        if (_isStopped)
            return;

        _isLaserActive = false;
        if (_aimLaserLine != null)
            _aimLaserLine.enabled = false;

        if (_muzzleParticle != null)
            _muzzleParticle.Play();

        if (_lockedShootDirection == Vector3.zero)
            UpdateLockedAim();

        if (Physics.Raycast(_lockedShootOrigin, _lockedShootDirection, out RaycastHit hitInfo, TotalShotRange, _playerLayer, QueryTriggerInteraction.Ignore))
        {
            var health = hitInfo.collider.GetComponentInParent<AbstractHealth>();
            if (health != null)
            {
                if (_hitParticle != null)
                    Instantiate(_hitParticle, hitInfo.point, Quaternion.LookRotation(hitInfo.normal));

                health.TakeDamage(_damage);
            }
        }
    }

    public void FinishShootingAndOrbit()
    {
        if (_isStopped)
            return;

        _lockedShootDirection = Vector3.zero;
        _currentOrbitRadius = Mathf.Max(MinOrbitRadius, _shootDistance + Random.Range(-_orbitRadiusVariance, _orbitRadiusVariance));
        _orbitDirection = Random.value > HalfChance ? ClockwiseDirection : CounterClockwiseDirection;
        _stateTimer = _orbitDuration;
        _currentState = BossState.Orbit;
    }

    private void HandleApproach(Vector3 dirToPlayer, float distance)
    {
        if (distance <= _shootDistance)
        {
            StartShootingSequence(dirToPlayer);
            return;
        }

        _animator.SetMoving(true);
        Vector3 nextPos = _rigidbody.position + dirToPlayer * (_moveSpeed * Time.fixedDeltaTime);
        _rigidbody.MovePosition(nextPos);
    }

    private void StartShootingSequence(Vector3 flatDirToPlayer)
    {
        _animator.SetMoving(false);
        _currentState = BossState.ShootingSequence;

        if (flatDirToPlayer != Vector3.zero)
        {
            Quaternion lookAtPlayer = Quaternion.LookRotation(flatDirToPlayer);
            _targetAimRotation = lookAtPlayer * Quaternion.Euler(0f, _aimYawOffset, 0f);
        }

        _animator.TriggerAttack();

        if (_laserDelayCoroutine != null)
            StopCoroutine(_laserDelayCoroutine);

        _laserDelayCoroutine = StartCoroutine(ActivateLaserAfterRaiseRoutine());
    }

    private IEnumerator ActivateLaserAfterRaiseRoutine()
    {
        yield return new WaitForSeconds(_laserStartDelay);

        if (_isStopped || _currentState != BossState.ShootingSequence)
            yield break;

        UpdateLockedAim();

        if (_aimLaserLine != null)
        {
            _isLaserActive = true;
            _aimLaserLine.enabled = true;
            _aimLaserLine.SetPosition(LaserStartPointIndex, _lockedShootOrigin);
            _aimLaserLine.SetPosition(LaserEndPointIndex, _lockedShootOrigin + _lockedShootDirection * TotalShotRange);
        }
    }

    private void UpdateLockedAim()
    {
        _lockedShootOrigin = _muzzlePoint != null ? _muzzlePoint.position : transform.position + Vector3.up * DefaultMuzzleHeight;
        Vector3 lockedTargetPoint = _target.position + Vector3.up * TargetCenterHeight;
        _lockedShootDirection = (lockedTargetPoint - _lockedShootOrigin).normalized;
    }

    private void HandleOrbit(Vector3 dirToPlayer, float currentDistance)
    {
        _stateTimer -= Time.fixedDeltaTime;

        if (_stateTimer <= 0f)
        {
            _currentState = BossState.Approach;
            return;
        }

        _animator.SetMoving(true);

        Vector3 tangent = Vector3.Cross(Vector3.up, dirToPlayer) * _orbitDirection;
        float radiusError = currentDistance - _currentOrbitRadius;
        Vector3 radialCorrection = dirToPlayer * Mathf.Clamp(radiusError, -MaxRadialClamp, MaxRadialClamp);

        Vector3 moveDir = (tangent + radialCorrection * RadialCorrectionWeight).normalized;
        Vector3 nextPos = _rigidbody.position + moveDir * (_moveSpeed * Time.fixedDeltaTime);
        _rigidbody.MovePosition(nextPos);
    }

    private void PerformEvadeJump()
    {
        _aimTimer = 0f;
        _nextEvadeTime = Time.time + _evadeCooldown;
        _currentState = BossState.EvadeJump;
        _animator.SetMoving(false);
        if (_laserDelayCoroutine != null)
            StopCoroutine(_laserDelayCoroutine);
        _isLaserActive = false;
        if (_aimLaserLine != null)
            _aimLaserLine.enabled = false;
        Vector3 backDir = -transform.forward;
        Vector3 sideDir = transform.right * (Random.value > HalfChance ? SideJumpMultiplier : -SideJumpMultiplier);
        Vector3 jumpDirection = (backDir + sideDir).normalized;
        _rigidbody.linearVelocity = Vector3.zero;
        Vector3 jumpImpulse = jumpDirection * _jumpBackForce + Vector3.up * _jumpUpForce;
        _rigidbody.AddForce(jumpImpulse, ForceMode.VelocityChange);
        _stateTimer = EvadeJumpDuration;
    }

    private void HandleEvadeJump()
    {
        _stateTimer -= Time.fixedDeltaTime;
        if (_stateTimer <= 0f && Mathf.Abs(_rigidbody.linearVelocity.y) < GroundedVerticalVelocityThreshold)
        {
            _currentState = BossState.Approach;
        }
    }
}