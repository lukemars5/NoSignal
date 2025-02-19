using UnityEngine;

public class Door : MonoBehaviour, IInteractable
{
	private bool _toggle;
	[SerializeField] private Animator animator;

	public void Interact(GameObject caller)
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