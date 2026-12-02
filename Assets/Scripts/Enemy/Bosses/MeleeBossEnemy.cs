using UnityEngine;

[RequireComponent(typeof(EnemyMuver))]
[RequireComponent(typeof(EnemyAttacker))]
public class MeleeBossEnemy : AbstractEnemy
{
    private EnemyMuver _mover;
    private EnemyAttacker _attacker;

    protected override void Awake()
    {
        base.Awake();
        _mover = GetComponent<EnemyMuver>();
        _attacker = GetComponent<EnemyAttacker>();
    }

    public override void Initialize()
    {
        base.Initialize();
        _mover.ResetMover();
        _attacker.ResetAttacker();
    }

    protected override void OnDeathStarted()
    {
        _mover.StopMovement();
        _attacker.StopAttacking();
    }

    protected override void OnDeathFinished()
    {
        base.OnDeathFinished();
        Destroy(gameObject);
    }
}