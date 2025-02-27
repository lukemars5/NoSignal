using UnityEngine;
using Random = UnityEngine.Random;

public class Keycard : WorldItem
{
	private void Awake()
	{
		transform.rotation = Quaternion.Euler(0, Random.Range(0, 360), 0);
	}

	public override void Interact(GameObject caller)
	{
		base.Interact(caller);
		
		PuzzleManager.Instance.KeycardCollected();
	}
	
	public void SetColour(Color colour)
	{
		GetComponent<MeshRenderer>().material.color = colour;
	}
}
