using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class InventoryUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Inventory inventory;
    [SerializeField] private RectTransform contentContainer;
    [SerializeField] private GameObject slotPrefab;
    [SerializeField] private RawImage noteImageHolder;
    
    private readonly List<InventorySlot> _slots = new();
    
    private void Start()
    {
        inventory.OnInventoryUpdatedCallback += UpdateUI;

        for (int i = 0; i < inventory.Capacity; i++)
        {
            _slots.Add(Instantiate(slotPrefab, contentContainer).GetComponent<InventorySlot>());
            _slots[i].SetInventoryUIReference(this);
        }
    }

    private void UpdateUI()
    {
        for (int i = 0; i < _slots.Count; i++)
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

    public void ReadItem(ReadableItem item)
    {
        noteImageHolder.gameObject.SetActive(true);
        noteImageHolder.texture = item.Image;
        
        Vector2 newSize = noteImageHolder.rectTransform.sizeDelta;
        
        if (item.Image.width * item.Image.height > 2500000)
        {
            float divisor = (float)item.Image.width * item.Image.height / 2500000;
            
            newSize.x = item.Image.width / divisor;
            newSize.y = item.Image.height / divisor;
        }
        else
        {
            newSize.x = item.Image.width;
            newSize.y = item.Image.height;
        }
        
        noteImageHolder.rectTransform.sizeDelta = newSize;
    }
}
