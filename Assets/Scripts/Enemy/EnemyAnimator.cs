using UnityEngine;

public class EnemyAnimator : MonoBehaviour
{
    private int _isMovingHash;
    private int _attackHash;
    private int _isDeadHash;
    private int _hasWeaponHash;

    private Animator _currentAnimator;

    private void Awake()
    {
        _isMovingHash = Animator.StringToHash(Constants.EnemyIsMoving);
        _attackHash = Animator.StringToHash(Constants.EnemyAttack);
        _isDeadHash = Animator.StringToHash(Constants.EnemyIsDead);
        _hasWeaponHash = Animator.StringToHash(Constants.EnemyHasWeapon);
    }

    public void SetAnimator(Animator animator)
    {
        _currentAnimator = animator;
    }

    public void SetMoving(bool isMoving)
    {
        if (_currentAnimator != null)
            _currentAnimator.SetBool(_isMovingHash, isMoving);
    }

    public void TriggerAttack()
    {
        if (_currentAnimator != null)
            _currentAnimator.SetTrigger(_attackHash);
    }

    public void SetDead(bool isDead)
    {
        if (_currentAnimator != null)
            _currentAnimator.SetBool(_isDeadHash, isDead);
    }

    public void SetHasWeapon(bool hasWeapon)
    {
        if (_currentAnimator != null)
            _currentAnimator.SetBool(_hasWeaponHash, hasWeapon);
    }
}