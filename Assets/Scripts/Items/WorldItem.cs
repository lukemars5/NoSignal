using UnityEngine;

public class WorldItem : MonoBehaviour, IInteractable
{
    [field: SerializeField] public Item Item { get; private set; }

    private void Start()
    {
        name = Item.ItemName;
    }

    public virtual void Interact(GameObject caller)
    {
        if (caller.TryGetComponent(out Inventory inventory))
        {
            inventory.AddItem(Item);
            Destroy(gameObject);
        }
    }
}
