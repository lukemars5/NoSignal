using UnityEngine;
using Random = UnityEngine.Random;

public class Monitor : MonoBehaviour, IInteractable
{
    private int _currentColourIndex;
    private Color _currentColour;
    private MeshRenderer _meshRenderer;

    private void Awake()
    {
        _meshRenderer = GetComponent<MeshRenderer>();
        _currentColour = _meshRenderer.materials[0].color;  // Change to 1 when separate tex set is added
    }

    private void Start()
    {
        _currentColourIndex = Random.Range(0, PuzzleManager.Instance.PossibleColours.Length);
        UpdateColour();
    }

    public void Interact(GameObject caller)
    {
        CycleColour();
    }

    private void CycleColour()
    {
        _currentColourIndex++;
        
        if (_currentColourIndex >= PuzzleManager.Instance.PossibleColours.Length)
        {
            _currentColourIndex = 0;
        }
        
        UpdateColour();
    }

    private void UpdateColour()
    {
        _currentColour = PuzzleManager.Instance.PossibleColours[_currentColourIndex];
        _meshRenderer.materials[0].color = _currentColour;  // Change to 1 when separate tex set is added
    }
}
