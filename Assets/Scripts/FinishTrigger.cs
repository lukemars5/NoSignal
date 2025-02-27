using UnityEngine;

public class FinishTrigger : MonoBehaviour
{
    private bool _hasTriggered;
    
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && !_hasTriggered)
        {
            PuzzleManager.Instance.FinishGame();
            _hasTriggered = true;
        }
    }
}
