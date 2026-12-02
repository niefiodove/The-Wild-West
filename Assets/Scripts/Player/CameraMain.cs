using System.Collections;
using UnityEngine;

public class CameraMain : MonoBehaviour
{
    private const float CenterLerpFactor = 0.5f;
    private const float MinRiseSmoothTime = 0.5f;
    private const float DeathHorizontalFollowSpeed = 2f;
    private const float SwayYawSpeedMultiplier = 0.7f;
    private const float SwayYawAngleMultiplier = 0.8f;
    private const float TopDownPitchAngle = 90f;

    [Header("References")]
    [SerializeField] private Transform _target;
    [SerializeField] private Transform _cameraTransform;
    [SerializeField] private PlayerInput _input;

    [Header("Focus Points (relative to target)")]
    [SerializeField] private Vector3 _feetOffset = new Vector3(0f, 0.2f, 0f);
    [SerializeField] private Vector3 _headOffset = new Vector3(0f, 1.8f, 0f);

    [Header("Camera Settings")]
    [SerializeField] private float _distance = 5f;
    [SerializeField] private float _horizontalSensitivity = 2f;
    [SerializeField] private float _verticalSensitivity = 2f;
    [SerializeField] private float _minPitch = -60f;
    [SerializeField] private float _maxPitch = 60f;
    [SerializeField] private float _smoothSpeed = 10f;

    [Header("Death Camera")]
    [SerializeField] private float _deathHeight = 14f;
    [SerializeField] private float _deathRiseSpeed = 2.5f;
    [SerializeField] private float _deathRotateSpeed = 3f;
    [SerializeField] private float _swaySpeed = 1.8f;
    [SerializeField] private float _swayAngle = 6f;

    private float _yaw;
    private float _pitch;
    private Vector3 _currentFocusPoint;
    private bool _isDeadMode;

    public Transform CameraTransform => _cameraTransform;
    public Vector3 Forward { get; private set; }
    public Vector3 Right { get; private set; }

    private void Awake()
    {
        if (_cameraTransform == null)
            _cameraTransform = GetComponentInChildren<Camera>()?.transform;

        _currentFocusPoint = _target.position + Vector3.Lerp(_feetOffset, _headOffset, CenterLerpFactor);
    }

    private void LateUpdate()
    {
        if (_isDeadMode)
            return;

        UpdateRotation();
        UpdateFocusPoint();
        UpdateCameraPosition();
        UpdateDirections();
    }

    public void StartDeathCamera()
    {
        if (_isDeadMode)
            return;

        _isDeadMode = true;
        StartCoroutine(DeathCameraRoutine());
    }

    private IEnumerator DeathCameraRoutine()
    {
        float elapsedTime = 0f;
        float currentHeightOffset = _cameraTransform.position.y - _target.position.y;
        float heightVelocity = 0f;
        float startYaw = _cameraTransform.eulerAngles.y;
        float smoothTime = Mathf.Max(MinRiseSmoothTime, _deathRiseSpeed);

        while (_target != null)
        {
            float unscaledDelta = Time.unscaledDeltaTime;
            elapsedTime += unscaledDelta;

            currentHeightOffset = Mathf.SmoothDamp(
                currentHeightOffset,
                _deathHeight,
                ref heightVelocity,
                smoothTime,
                Mathf.Infinity,
                unscaledDelta
            );

            Vector3 targetPos = new Vector3(_target.position.x, _target.position.y + currentHeightOffset, _target.position.z);
            float newX = Mathf.Lerp(_cameraTransform.position.x, targetPos.x, unscaledDelta * DeathHorizontalFollowSpeed);
            float newZ = Mathf.Lerp(_cameraTransform.position.z, targetPos.z, unscaledDelta * DeathHorizontalFollowSpeed);
            _cameraTransform.position = new Vector3(newX, targetPos.y, newZ);

            float swayRoll = Mathf.Sin(elapsedTime * _swaySpeed) * _swayAngle;
            float swayYaw = startYaw + Mathf.Cos(elapsedTime * (_swaySpeed * SwayYawSpeedMultiplier)) * (_swayAngle * SwayYawAngleMultiplier);

            Quaternion targetRotation = Quaternion.Euler(TopDownPitchAngle, swayYaw, swayRoll);
            _cameraTransform.rotation = Quaternion.Slerp(_cameraTransform.rotation, targetRotation, unscaledDelta * _deathRotateSpeed);

            yield return null;
        }
    }

    private void UpdateRotation()
    {
        _yaw += _input.HorizontalRotation * _horizontalSensitivity;
        _pitch = Mathf.Clamp(_pitch - _input.VerticalRotation * _verticalSensitivity, _minPitch, _maxPitch);
    }

    private void UpdateFocusPoint()
    {
        float t = 1f - Mathf.InverseLerp(_minPitch, _maxPitch, _pitch);
        Vector3 targetFocusPoint = _target.position + Vector3.Lerp(_feetOffset, _headOffset, t);

        _currentFocusPoint = Vector3.Lerp(_currentFocusPoint, targetFocusPoint, Time.deltaTime * _smoothSpeed);
    }

    private void UpdateCameraPosition()
    {
        Quaternion rotation = Quaternion.Euler(_pitch, _yaw, 0f);
        Vector3 offset = rotation * new Vector3(0f, 0f, -_distance);
        Vector3 targetPosition = _currentFocusPoint + offset;

        _cameraTransform.position = Vector3.Lerp(_cameraTransform.position, targetPosition, Time.deltaTime * _smoothSpeed);
        _cameraTransform.LookAt(_currentFocusPoint);
    }

    private void UpdateDirections()
    {
        Forward = Vector3.ProjectOnPlane(_cameraTransform.forward, Vector3.up).normalized;
        Right = Vector3.ProjectOnPlane(_cameraTransform.right, Vector3.up).normalized;
    }
}