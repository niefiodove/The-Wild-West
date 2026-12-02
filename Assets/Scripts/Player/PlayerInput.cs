using UnityEngine;

public class PlayerInput : MonoBehaviour
{
    public float Horizontal { get; private set; }
    public float Vertical { get; private set; }
    public bool IsJumping { get; private set; }
    public bool IsAttack { get; private set; }
    public bool IsChangeWeapon { get; private set; }
    public bool IsInteract { get; private set; }
    public float VerticalRotation { get; private set; }
    public float HorizontalRotation { get; private set; }

    private void Awake()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    private void Update()
    {
        Horizontal = Input.GetAxis(Constants.Horizontal);
        Vertical = Input.GetAxis(Constants.Vertical);

        IsJumping = Input.GetButtonDown(Constants.Jump);
        IsAttack = Input.GetButtonDown(Constants.Attack);
        IsChangeWeapon = Input.GetButtonDown(Constants.ChangeWeapon);
        IsInteract = Input.GetButtonDown(Constants.Interact);

        VerticalRotation = Input.GetAxis(Constants.MouseY);
        HorizontalRotation = Input.GetAxis(Constants.MouseX);
    }
}