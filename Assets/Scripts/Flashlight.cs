using UnityEngine;
using UnityEngine.InputSystem;

public class Flashlight : MonoBehaviour
{
    [SerializeField] private Vector3 aimPosition = new(0.0f, -0.25f, 0.0f);
    
    [Header("References")]
    [SerializeField] private GameObject flashlight;
    
    private Vector3 _defaultPosition;
    private InputAction _flashlightAction;
    private InputAction _aimAction;

    private void Awake()
    {
        PlayerInput playerInput = GetComponent<PlayerInput>();
        _flashlightAction = playerInput.actions["Flashlight"];
        _aimAction = playerInput.actions["Aim"];
    }

    private void Start()
    {
        _defaultPosition = flashlight.transform.localPosition;
    }

    private void Update()
    {
        if (_flashlightAction.WasPressedThisFrame())
        {
            flashlight.SetActive(!flashlight.activeSelf);
        }

        if (_aimAction.IsPressed() && flashlight.activeSelf)
        {
            flashlight.transform.localPosition = aimPosition;
        }
        else
        {
            flashlight.transform.localPosition = _defaultPosition;
        }
    }
}
