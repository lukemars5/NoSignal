using UnityEngine;
using UnityEngine.SceneManagement;

public class PuzzleManager : MonoBehaviour
{
	public static PuzzleManager Instance { get; private set; }

	public Color[] PossibleColours { get; private set; } = { Color.black, Color.white, Color.red, Color.green, Color.blue, Color.yellow };

	[Header("References - Lobby")]
	[SerializeField] private Door lobbyDoor;

	[Header("References - Office")]
	[SerializeField] private Door officeDoor;
	[SerializeField] private Monitor[] firstRowMonitors;
	[SerializeField] private Monitor[] secondRowMonitors;
	
	[Header("References - Storage")]
	[SerializeField] private PlayerMovement player;
	[SerializeField] private Door storageDoor;

	[Header("References")]
	[SerializeField] private GameObject escapeScreen;

	private int _activatedFuseBoxes;
	private int _targetFuseBoxes;
	private int _keycardsCollected;
	private int _targetKeycards;

	private readonly int[] _firstRowColourOrder = { 0, 1, 1, 0, 1 };
	private readonly int[] _secondRowColourOrder = { 2, 3, 2, 5, 4 };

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
		QualitySettings.vSyncCount = 0;
		Application.targetFrameRate = 240;
		
		_targetFuseBoxes = FindObjectsOfType<FuseBox>().Length;

		if (firstRowMonitors.Length > _firstRowColourOrder.Length || secondRowMonitors.Length > _secondRowColourOrder.Length)
		{
			Debug.LogError("Monitor array length is greater than the colour order array length.");
		}

		foreach (Keycard keycard in FindObjectsOfType<Keycard>())
		{
			keycard.SetColour(PossibleColours[Random.Range(0 + _targetKeycards, PossibleColours.Length)]);
			_targetKeycards++;
		}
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

	public void CheckMonitors()
	{
		for (int i = 0; i < firstRowMonitors.Length; i++)
		{
			if (firstRowMonitors[i].CurrentColourIndex != _firstRowColourOrder[i])
			{
				return;
			}
		}

		for (int i = 0; i < secondRowMonitors.Length; i++)
		{
			if (secondRowMonitors[i].CurrentColourIndex != _secondRowColourOrder[i])
			{
				return;
			}
		}

		UnlockDoor(officeDoor);
	}

	public void KeycardCollected()
	{
		_keycardsCollected++;

		if (_keycardsCollected == _targetKeycards)
		{
			UnlockDoor(storageDoor);
		}
	}

	public void FinishGame()
	{
		player.SetCanMove(false);
		escapeScreen.SetActive(true);

		Invoke(nameof(EndGame), 2.5f);
	}
	
	private void EndGame()
	{
		SceneManager.LoadScene(0);
		Cursor.lockState = CursorLockMode.None;
		Cursor.visible = true;
	}
}