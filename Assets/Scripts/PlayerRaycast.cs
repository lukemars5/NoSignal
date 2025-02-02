using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerRaycast : MonoBehaviour
{
    [SerializeField] private PlayerInput playerInput;
    
    public GameObject openText;
    public GameObject closeText;
    public float interactionDistance;
    public LayerMask layers;
    
    private InputAction _interactAction;

    private void Awake()
    {
        _interactAction = playerInput.actions["Interact"];
    }

    void Update()
    {
        if (Physics.Raycast(transform.position, transform.forward, out RaycastHit hit, interactionDistance, layers))
        {
            // Prefer caching the component instead of calling GetComponent every frame as it's an expensive operation
            // TryGetComponent allows you to cache the component (if it's valid) in one statement, the same as the Raycast above
            if (hit.collider.gameObject.TryGetComponent(out Door door))
            {
                openText.SetActive(true);
                if (_interactAction.WasPressedThisFrame())
                {
                    door.openClose();
                }
            }
            else
            {
                openText.SetActive(false);
            }
        }
        else
        {
            openText.SetActive(false);
        }
    }
}
