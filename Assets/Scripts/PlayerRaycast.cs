using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerRaycast : MonoBehaviour
{
    [SerializeField] private PlayerInput playerInput;
    [SerializeField] private GameObject playerObject;
    
    public GameObject interactText;
    public float interactionDistance;
    public LayerMask layers;

    private InputAction _interactAction;

    private void Awake()
    {
        _interactAction = playerInput.actions["Interact"];
    }

    private void Update()
    {
        interactText.SetActive(false);
        
        if (Physics.Raycast(transform.position, transform.forward, out RaycastHit hit, interactionDistance, layers))
        {
            if (hit.collider.gameObject.TryGetComponent(out IInteractable interactable))
            {
                interactText.SetActive(true);
                
                if (_interactAction.WasPressedThisFrame())
                {
                    interactable.Interact(playerObject);
                }
            }
        }
    }
}
