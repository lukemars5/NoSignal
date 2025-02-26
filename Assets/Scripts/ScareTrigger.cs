using UnityEngine;

public class ScareTrigger : MonoBehaviour
{
	private bool _hasTriggered;
	private AudioSource _audioSource;

	private void Awake()
	{
		_audioSource = GetComponent<AudioSource>();
	}

	private void OnTriggerEnter(Collider other)
	{
		if (!other.CompareTag("Player") || _hasTriggered) return;
		
		Enemy.Instance.StartMoving();
		_audioSource.Play();
		
		_hasTriggered = true;
		
		Invoke(nameof(Disable), _audioSource.clip.length);	// Ensure audio can fully play before disabling
	}

	private void Disable()
	{
		gameObject.SetActive(false);
	}
}
