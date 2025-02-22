using UnityEngine;
using UnityEngine.InputSystem;

public class CameraLook : MonoBehaviour
{
    [SerializeField] private float lookSpeed = 0.1f;
    [SerializeField] private float lookXLimit = 90.0f;
    
    [Header("References")]
    [SerializeField] private PlayerMovement player;

    private float _rotationX;
    private InputAction _lookAction;
    
    private void Start()
    {
        _lookAction = player.PlayerInput.actions["Look"];
    }

    private void Update()
    {
        if (player.canMove)
        {
            _rotationX += -_lookAction.ReadValue<Vector2>().y * lookSpeed;
            _rotationX = Mathf.Clamp(_rotationX, -lookXLimit, lookXLimit);
            transform.localRotation = Quaternion.Euler(_rotationX, 0, 0);
            player.transform.rotation *= Quaternion.Euler(0, _lookAction.ReadValue<Vector2>().x * lookSpeed, 0);
        }
    }
}
