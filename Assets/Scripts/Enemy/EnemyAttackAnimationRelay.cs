using UnityEngine;

public class EnemyAttackAnimationRelay : MonoBehaviour
{
    private EnemyAttacker _attacker;

    private void Awake()
    {
        _attacker = GetComponentInParent<EnemyAttacker>();
    }

    public void OnEnemyAttackHit()
    {
        if (_attacker != null)
            _attacker.DealDamage();
    }
}