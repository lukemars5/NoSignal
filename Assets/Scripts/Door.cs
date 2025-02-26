using UnityEngine;

public class Door : MonoBehaviour, IInteractable
{
	[field: SerializeField] public bool CanInteract { get; private set; }
	
	[SerializeField] private Animator animator;
	
	private bool _toggle;

	public void Interact(GameObject caller)
	{
		if (CanInteract)
		{
			_toggle = !_toggle;
			if (_toggle == false)
			{
				animator.ResetTrigger("Open");
				animator.SetTrigger("Close");
			}
			else
			{
				animator.ResetTrigger("Close");
				animator.SetTrigger("Open");
			}
		}
	}
	
	public void SetCanInteract(bool value)
	{
		CanInteract = value;
	}
}