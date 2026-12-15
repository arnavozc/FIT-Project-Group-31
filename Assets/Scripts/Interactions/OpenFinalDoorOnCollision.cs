
using UnityEngine;

public class OpenFinalDoorOnCollision : MonoBehaviour
{
    [SerializeField] private FinalExitDoorController doorController;

    private bool alreadyTriggered;

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player") || alreadyTriggered)
            return;

        Debug.Log("Player entered final door trigger.");

        bool allPuzzlesCompleted =
            PuzzleProgress.IsCompleted("P1") &&
            PuzzleProgress.IsCompleted("P2") &&
            PuzzleProgress.IsCompleted("P3");

        if (!allPuzzlesCompleted)
        {
            Debug.Log("You must complete all three puzzles before opening the final door!");
            return;
        }

        alreadyTriggered = true;

        if (doorController != null)
            doorController.OpenDoor();
        else
            Debug.LogError("FinalExitDoorController is not assigned!", this);
    }
}
