using UnityEngine;

[RequireComponent(typeof(Animator))]
public class CharactersAnimator : MonoBehaviour
{
    private int _runHash;
    private int _runBackHash;
    private int _jumpHash;
    private int _attackHash;
    private int _isRangedAttackHash;
    private int _isDieHash;

    private Animator _animator;

    private void Awake()
    {
        _animator = GetComponent<Animator>();

        _runHash = Animator.StringToHash(Constants.AnimatorRun);
        _runBackHash = Animator.StringToHash(Constants.AnimatorRunBack);
        _jumpHash = Animator.StringToHash(Constants.AnimatorJump);
        _attackHash = Animator.StringToHash(Constants.AnimatorAttack);
        _isRangedAttackHash = Animator.StringToHash(Constants.AnimatorIsRangedAttack);
        _isDieHash = Animator.StringToHash(Constants.AnimatorIsDie);
    }

    public void TriggerJump()
    {
        _animator.SetTrigger(_jumpHash);
    }

    public void TriggerRun(bool isRunning, float direction)
    {
        _animator.SetBool(_runHash, false);
        _animator.SetBool(_runBackHash, false);

        if (isRunning)
        {
            if (direction >= 0)
                _animator.SetBool(_runHash, true);
            else
                _animator.SetBool(_runBackHash, true);
        }
    }

    public void TriggerAttack()
    {
        _animator.SetTrigger(_attackHash);
    }

    public void SetRangedAttack(bool isRanged)
    {
        _animator.SetBool(_isRangedAttackHash, isRanged);
    }

    public void SetDie(bool isDie)
    {
        _animator.SetBool(_isDieHash, isDie);
    }
}