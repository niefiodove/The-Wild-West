using UnityEngine;

[RequireComponent(typeof(RangedBossAI))]
public class RangedBossEnemy : AbstractEnemy
{
    private RangedBossAI _ai;

    protected override void Awake()
    {
        base.Awake();
        _ai = GetComponent<RangedBossAI>();
    }

    public override void Initialize()
    {
        base.Initialize();
        EnemyAnimator.SetHasWeapon(true);
        _ai.ResetAI();
    }

    protected override void OnDeathStarted()
    {
        _ai.StopAI();
    }

    protected override void OnDeathFinished()
    {
        base.OnDeathFinished();
        Destroy(gameObject);
    }
}
