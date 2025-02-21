using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class Inventory : MonoBehaviour
{
	public delegate void OnInventoryUpdated();
	public OnInventoryUpdated OnInventoryUpdatedCallback;
	
	[field: SerializeField] public int Capacity { get; private set; } = 12;
	[field: SerializeField] public List<Item> Items { get; private set; } = new();
	
	[Header("References")]
	[SerializeField] private PlayerRaycast playerRaycast;
	[SerializeField] private GameObject inventoryUI;

	private bool _isOpen;
	private Player _player;
	private PlayerInput _playerInput;
	private InputAction _inventoryAction;
	
	private void Awake()
	{
		_player = GetComponent<Player>();
		_playerInput = GetComponent<PlayerInput>();
		_inventoryAction = _playerInput.actions["Inventory"];
	}

	private void Update()
	{
		if (_inventoryAction.WasPressedThisFrame() && !playerRaycast.IsReading)
		{
			if (_isOpen)
			{
				CloseInventory();
			}
			else
			{
				OpenInventory();
			}
		}
	}

	private void CloseInventory()
	{
		_player.canMove = true;
		Cursor.lockState = CursorLockMode.Locked;
		Cursor.visible = false;
		inventoryUI.SetActive(false);
		_isOpen = false;
	}

	private void OpenInventory()
	{
		_player.canMove = false;
		Cursor.lockState = CursorLockMode.Confined;
		Cursor.visible = true;
		inventoryUI.SetActive(true);
		_isOpen = true;
	}

	public void AddItem(Item item)
	{
		Items.Add(item);
		
		OnInventoryUpdatedCallback?.Invoke();
	}

	public void RemoveItem(Item item)
	{
		Items.Remove(item);
		
		OnInventoryUpdatedCallback?.Invoke();
	}
}
