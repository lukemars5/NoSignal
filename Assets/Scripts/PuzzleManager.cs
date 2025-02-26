using UnityEngine;

public class PuzzleManager : MonoBehaviour
{
	public static PuzzleManager Instance { get; private set; }

	public Color[] PossibleColours { get; private set; } = { Color.black, Color.white, Color.red, Color.green, Color.blue, Color.yellow };

	[Header("References - Lobby")]
	[SerializeField] private Door lobbyDoor;

	[Header("References - Office")]
	[SerializeField] private Monitor[] firstRowMonitors;

	[SerializeField] private Monitor[] secondRowMonitors;
	[SerializeField] private Monitor[] thirdRowMonitors;

	private int _activatedFuseBoxes;
	private int _targetFuseBoxes;

	private void Awake()
	{
		if (Instance == null)
		{
			Instance = this;
		}
		else
		{
			Destroy(gameObject);
		}
	}

	private void Start()
	{
		_targetFuseBoxes = FindObjectsOfType<FuseBox>().Length;
	}

	private static void UnlockDoor(Door door)
	{
		door.SetCanInteract(true);
	}

	public void ActivateFuseBox()
	{
		_activatedFuseBoxes++;

		if (_activatedFuseBoxes == _targetFuseBoxes)
		{
			UnlockDoor(lobbyDoor);
		}
	}
}