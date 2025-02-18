using UnityEngine;

public class ScareTrigger : MonoBehaviour
{
	private Material _material;
	
	private void Awake()
	{
		_material = GetComponent<MeshRenderer>().material;
	}

	private void OnTriggerEnter(Collider other)
	{
		_material.color = new Color(0, 1, 0, 0.5f);
		
		Enemy.Instance.StartMoving();
	}

	private void OnTriggerExit(Collider other)
	{
		_material.color = new Color(1, 0, 0, 0.5f);
	}
}
