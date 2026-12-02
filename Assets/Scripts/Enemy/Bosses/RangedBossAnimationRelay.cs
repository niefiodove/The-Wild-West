using UnityEngine;

public class RangedBossAnimationRelay : MonoBehaviour
{
    private RangedBossAI _bossAI;

    private void Awake()
    {
        _bossAI = GetComponentInParent<RangedBossAI>();
    }

    public void OnBossShootFire()
    {
        if (_bossAI != null)
            _bossAI.ExecuteLockedShot();
    }

    public void OnBossShootFinished()
    {
        if (_bossAI != null)
            _bossAI.FinishShootingAndOrbit();
    }
}