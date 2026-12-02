using System.Collections;
using UnityEngine;

public class PlayerAttacker : MonoBehaviour
{
    private const int DefaultWeaponIndex = 0;
    private const int NextWeaponStep = 1;

    [SerializeField] private AbstractWeapon[] _weapons;
    [SerializeField] private CameraMain _camera;
    [SerializeField, Range(-30f, 30f)] private float _verticalOffset = 0f;
    [SerializeField] private float _switchDelay = 0.3f;

    private CharactersAnimator _animator;
    private PlayerInput _input;
    private int _currentWeaponIndex;
    private Coroutine _switchCoroutine;
    private bool _isSwitching;

    public AbstractWeapon CurrentWeapon => _weapons[_currentWeaponIndex];

    private void Awake()
    {
        _input = GetComponent<PlayerInput>();
        _animator = GetComponent<CharactersAnimator>();

        if (_weapons == null || _weapons.Length == 0)
        {
            enabled = false;
            return;
        }

        SelectWeapon(DefaultWeaponIndex);
    }

    private void Update()
    {
        if (_input.IsChangeWeapon && !_isSwitching)
        {
            int newIndex = (_currentWeaponIndex + NextWeaponStep) % _weapons.Length;
            bool needsDelay = !_weapons[_currentWeaponIndex].IsRanged && _weapons[newIndex].IsRanged;

            if (needsDelay)
            {
                if (_switchCoroutine != null)
                    StopCoroutine(_switchCoroutine);

                _switchCoroutine = StartCoroutine(SwitchWeaponWithDelay(newIndex));
            }
            else
            {
                SelectWeapon(newIndex);
            }
        }

        if (_input.IsAttack && !_isSwitching)
            TryAttack();
    }

    private IEnumerator SwitchWeaponWithDelay(int newIndex)
    {
        _isSwitching = true;
        _animator.SetRangedAttack(_weapons[newIndex].IsRanged);

        yield return new WaitForSeconds(_switchDelay);

        SelectWeapon(newIndex);
        _isSwitching = false;
    }

    private void SelectWeapon(int index)
    {
        if (_weapons != null && _currentWeaponIndex >= 0 && _currentWeaponIndex < _weapons.Length)
            _weapons[_currentWeaponIndex].CancelAttack();

        _currentWeaponIndex = index;

        for (int i = 0; i < _weapons.Length; i++)
            _weapons[i].gameObject.SetActive(i == index);

        _animator.SetRangedAttack(CurrentWeapon.IsRanged);
    }

    private void TryAttack()
    {
        Vector3 direction = ApplyVerticalOffset(_camera.CameraTransform.forward, _verticalOffset);

        if (CurrentWeapon.TryAttack(direction))
            _animator.TriggerAttack();
    }

    private Vector3 ApplyVerticalOffset(Vector3 direction, float angleDegrees)
    {
        if (Mathf.Approximately(angleDegrees, 0f))
            return direction;

        Quaternion rotation = Quaternion.AngleAxis(angleDegrees, _camera.CameraTransform.right);
        return rotation * direction;
    }
}