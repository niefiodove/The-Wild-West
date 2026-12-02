using UnityEngine;

public class GameEndController : MonoBehaviour
{
    private const float NormalTimeScale = 1f;

    [Header("Common References")]
    [SerializeField] private CameraMain _camera;
    [SerializeField] private PlayerInput _playerInput;
    [SerializeField] private PlayerAttacker _playerAttacker;
    [SerializeField] private PlayerCharacterController _playerController;

    [Header("End Game Panels")]
    [SerializeField] private GameObject _victoryPanel;
    [SerializeField] private GameObject _deathPanel;

    private float _defaultFixedDeltaTime;
    private bool _isGameEnded;

    private void Awake()
    {
        _defaultFixedDeltaTime = Time.fixedDeltaTime;

        if (_playerInput == null) 
            _playerInput = GetComponent<PlayerInput>();

        if (_playerAttacker == null) 
            _playerAttacker = GetComponent<PlayerAttacker>();

        if (_playerController == null) 
            _playerController = GetComponent<PlayerCharacterController>();

        if (_camera == null) 
            _camera = FindFirstObjectByType<CameraMain>();

        if (_victoryPanel != null)
            _victoryPanel.SetActive(false);

        if (_deathPanel != null)
            _deathPanel.SetActive(false);
    }

    private void OnDisable()
    {
        ResetTimeScale();
    }

    public void TriggerVictory()
    {
        EndGame(_victoryPanel, NormalTimeScale);
    }

    public void TriggerDeath(float deathTimeScale)
    {
        EndGame(_deathPanel, deathTimeScale);
    }

    public void ResetTimeScale()
    {
        Time.timeScale = NormalTimeScale;
        Time.fixedDeltaTime = _defaultFixedDeltaTime;
    }

    private void EndGame(GameObject targetPanel, float timeScale)
    {
        if (_isGameEnded)
            return;

        _isGameEnded = true;

        Time.timeScale = timeScale;
        Time.fixedDeltaTime = _defaultFixedDeltaTime * timeScale;

        if (_playerInput != null)
            _playerInput.enabled = false;

        if (_playerAttacker != null)
            _playerAttacker.enabled = false;

        if (_playerController != null)
            _playerController.enabled = false;

        if (_camera != null)
            _camera.StartDeathCamera();

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        if (targetPanel != null)
            targetPanel.SetActive(true);
    }
}