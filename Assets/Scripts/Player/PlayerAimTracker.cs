using UnityEngine;

public class PlayerAimTracker : MonoBehaviour
{
    [SerializeField] private CameraMain _camera;
    [SerializeField] private float _maxAimDistance = 60f;
    [SerializeField] private LayerMask _enemyLayer;

    private RangedBossAI _currentAimedBoss;

    private void Update()
    {
        if (_camera == null || _camera.CameraTransform == null)
            return;

        Ray ray = new Ray(_camera.CameraTransform.position, _camera.CameraTransform.forward);
        RangedBossAI hitBoss = null;

        if (Physics.Raycast(ray, out RaycastHit hitInfo, _maxAimDistance, _enemyLayer, QueryTriggerInteraction.Ignore))
            hitBoss = hitInfo.collider.GetComponentInParent<RangedBossAI>();

        if (_currentAimedBoss != hitBoss)
        {
            if (_currentAimedBoss != null)
                _currentAimedBoss.SetAimedAt(false);

            _currentAimedBoss = hitBoss;
        }

        if (_currentAimedBoss != null)
            _currentAimedBoss.SetAimedAt(true);
    }
}