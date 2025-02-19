using System.Collections.Generic;
using UnityEngine;

public class Inventory : MonoBehaviour
{
    [SerializeField] private List<Item> items = new();

    public bool AddItem(Item item)
    {
        items.Add(item);

        return true;
    }
    
    public bool FindItem(Item item)
    {
        return items.Contains(item);
    }
    
    public bool RemoveItem(Item item)
    {
        return items.Remove(item);
    }
}
