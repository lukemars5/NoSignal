using UnityEngine;

public class InventoryUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Inventory inventory;
    [SerializeField] private RectTransform contentContainer;
    
    private InventorySlot[] _slots;
    
    private void Start()
    {
        inventory.OnInventoryUpdatedCallback += UpdateUI;
        
        _slots = contentContainer.GetComponentsInChildren<InventorySlot>();
    }

    private void UpdateUI()
    {
        Debug.Log("Inventory updated");

        for (int i = 0; i < _slots.Length; i++)
        {
            if (i < inventory.Items.Count)
            {
                _slots[i].SetItem(inventory.Items[i]);
            }
            else
            {
                _slots[i].ClearSlot();
            }
        }
    }
}
