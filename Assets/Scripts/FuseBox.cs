using UnityEngine;

public class FuseBox : MonoBehaviour, IInteractable
{
    [Header("References")]
    [SerializeField] private GameObject[] fuses;
    [SerializeField] private Item fuse;
    
    private int _inactiveFuseIndex;

    private void Start()
    {
        _inactiveFuseIndex = Random.Range(0, fuses.Length);
        fuses[_inactiveFuseIndex].SetActive(false);
    }

    public void Interact(GameObject caller)
    {
        if (caller.TryGetComponent(out Inventory inventory) && inventory.HasItem(fuse) && !fuses[_inactiveFuseIndex].activeSelf)
        {
            fuses[_inactiveFuseIndex].SetActive(true);
            inventory.RemoveItem(fuse);
            
            // send signal to game manager that one fusebox has been activated
        }
    }
}
