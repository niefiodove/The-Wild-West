using UnityEngine;

public class MeleeAnimationRelay : MonoBehaviour
{
    [SerializeField] private PlayerAttacker _playerAttacker;

    public void OnMeleeHitboxEnable()
    {
        if (_playerAttacker != null && _playerAttacker.CurrentWeapon is MeleeWeapon meleeWeapon)
        {
            meleeWeapon.EnableHitbox();
        }
    }

    public void OnMeleeHitboxDisable()
    {
        if (_playerAttacker != null && _playerAttacker.CurrentWeapon is MeleeWeapon meleeWeapon)
        {
            meleeWeapon.DisableHitbox();
        }
    }
}