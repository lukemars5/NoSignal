using UnityEngine;
using UnityEngine.InputSystem;

public class Flashlight : MonoBehaviour
{
    [SerializeField] private GameObject flashlight;
    
    private InputAction _flashlightAction;

    private void Awake()
    {
        _flashlightAction = GetComponent<PlayerInput>().actions["Flashlight"];
    }

    private void Update()
    {
        if (_flashlightAction.WasPressedThisFrame())
        {
            flashlight.SetActive(!flashlight.activeSelf);
        }
    }
}
