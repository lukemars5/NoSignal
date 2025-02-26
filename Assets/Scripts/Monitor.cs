using UnityEngine;
using Random = UnityEngine.Random;

public class Monitor : MonoBehaviour, IInteractable
{
    public int CurrentColourIndex { get; private set; }
    
    private MeshRenderer _meshRenderer;

    private void Awake()
    {
        _meshRenderer = GetComponent<MeshRenderer>();
    }

    private void Start()
    {
        CurrentColourIndex = Random.Range(0, PuzzleManager.Instance.PossibleColours.Length);
        UpdateColour();
    }

    public void Interact(GameObject caller)
    {
        CycleColour();
    }

    private void CycleColour()
    {
        CurrentColourIndex++;
        
        if (CurrentColourIndex >= PuzzleManager.Instance.PossibleColours.Length)
        {
            CurrentColourIndex = 0;
        }
        
        UpdateColour();
    }

    private void UpdateColour()
    {
        _meshRenderer.materials[0].color = PuzzleManager.Instance.PossibleColours[CurrentColourIndex];  // Change to 1 when separate tex set is added

        PuzzleManager.Instance.CheckMonitors();
    }
}
