using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class PlayerRaycast : MonoBehaviour
{
    private const int MAX_AREA = 2500000;   // Pixel area
    
    public bool IsReading => imageHolder.gameObject.activeSelf;
    
    [SerializeField] private PlayerInput playerInput;
    [SerializeField] private GameObject playerObject;
    [SerializeField] private RawImage imageHolder;
    
    public GameObject interactText;
    public float interactionDistance;
    public LayerMask layers;

    private Player _player;
    private InputAction _interactAction;

    private void Awake()
    {
        _player = playerObject.GetComponent<Player>();
        _interactAction = playerInput.actions["Interact"];
    }

    private void Update()
    {
        if (IsReading && _interactAction.WasPressedThisFrame())
        {
            imageHolder.gameObject.SetActive(false);
            _player.canMove = true;
            return;
        }
        
        interactText.SetActive(false);
        
        if (Physics.Raycast(transform.position, transform.forward, out RaycastHit hit, interactionDistance, layers))
        {
            if (hit.collider.gameObject.TryGetComponent(out IInteractable interactable))
            {
                interactText.SetActive(true);
                
                if (_interactAction.WasPressedThisFrame())
                {
                    interactable.Interact(playerObject);

                    if (interactable is WorldItem worldItem && worldItem.Item is ReadableItem readableItem)
                    {
                        imageHolder.gameObject.SetActive(true);
                        imageHolder.texture = readableItem.Image;

                        Vector2 newSize = imageHolder.rectTransform.sizeDelta;
                        
                        if (readableItem.Image.width * readableItem.Image.height > MAX_AREA)
                        {
                            float divisor = (float)readableItem.Image.width * readableItem.Image.height / MAX_AREA;
                            
                            newSize.x = readableItem.Image.width / divisor;
                            newSize.y = readableItem.Image.height / divisor;
                        }
                        else
                        {
                            newSize.x = readableItem.Image.width;
                            newSize.y = readableItem.Image.height;
                        }
                        
                        imageHolder.rectTransform.sizeDelta = newSize;
                        _player.canMove = false;
                    }
                }
            }
        }
    }
}
