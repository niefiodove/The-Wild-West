using UnityEngine;

[RequireComponent(typeof(EnemyMuver))]
[RequireComponent(typeof(EnemyAttacker))]
public class Enemy : AbstractEnemy
{
    [Header("Visual Models")]
    [SerializeField] private GameObject[] _visualModels;

    private EnemyMuver _mover;
    private EnemyAttacker _attacker;

    protected override void Awake()
    {
        base.Awake();
        _mover = GetComponent<EnemyMuver>();
        _attacker = GetComponent<EnemyAttacker>();
    }

    public void ResetState()
    {
        Initialize();
        _mover.ResetMover();
        _attacker.ResetAttacker();
    }

    protected override void SetupAnimator()
    {
        if (_visualModels == null || _visualModels.Length == 0)
        {
            base.SetupAnimator();
            return;
        }

        int randomIndex = UnityEngine.Random.Range(0, _visualModels.Length);

        for (int i = 0; i < _visualModels.Length; i++)
        {
            bool isSelected = (i == randomIndex);
            _visualModels[i].SetActive(isSelected);

            if (isSelected)
            {
                Animator modelAnimator = _visualModels[i].GetComponent<Animator>();
                EnemyAnimator.SetAnimator(modelAnimator);
            }
        }
    }

    protected override void OnDeathStarted()
    {
        _mover.StopMovement();
        _attacker.StopAttacking();
    }
}