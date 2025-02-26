using UnityEngine;

public class ScareTrigger : MonoBehaviour
{
	private Material _material;
	private bool _isDebug;
	private AudioSource audio;
	
	private void Awake()
	{
		_isDebug = Debug.isDebugBuild;

		if (_isDebug)
		{
			_material = GetComponent<MeshRenderer>().material;
		}
		else
		{
			GetComponent<MeshRenderer>().enabled = false;
		}
	}

	private void OnTriggerEnter(Collider other)
	{
		Enemy.Instance.StartMoving();

		if (_isDebug ) return;

		_material.color = new Color(0, 1, 0, 0.5f);
	}

	private void OnTriggerExit(Collider other)
	{
		if (_isDebug) return;

		_material.color = new Color(1, 0, 0, 0.5f);
	}
}
