
using UnityEngine;
using System.Collections.Generic;

public static class PuzzleProgress
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void Initialize()
    {
        ResetProgress();
    }

    // Number of unique puzzles completed
    public static int puzzlesCompleted = 0;

    // Completed puzzle IDs
    private static HashSet<string> completedPuzzles = new HashSet<string>();

    // Player's position before entering a puzzle
    public static Vector3 returnPosition;
    public static Quaternion returnRotation;
    public static bool hasReturnPosition = false;

    public static void ResetProgress()
    {
        puzzlesCompleted = 0;
        completedPuzzles.Clear();
        hasReturnPosition = false;

        Debug.Log("Puzzle progress reset!");
    }

    public static void RememberPlayer(Transform player)
    {
        if (player == null) return;

        returnPosition = player.position;
        returnRotation = player.rotation;
        hasReturnPosition = true;
    }

    public static void RestorePlayer(Transform player)
    {
        if (player == null || !hasReturnPosition) return;

        CharacterController characterController =
            player.GetComponent<CharacterController>();

        if (characterController != null)
            characterController.enabled = false;

        player.SetPositionAndRotation(returnPosition, returnRotation);

        if (characterController != null)
            characterController.enabled = true;

        hasReturnPosition = false;
    }

    public static void CompletePuzzle(string puzzleId)
    {
        if (completedPuzzles.Add(puzzleId))
        {
            puzzlesCompleted++;

            Debug.Log("COMPLETED PUZZLE ID: " + puzzleId);
            Debug.Log("Puzzles completed: " + puzzlesCompleted + "/3");
        }
        else
        {
            Debug.Log("Puzzle already registered: " + puzzleId);
        }
    }
    public static bool IsCompleted(string puzzleId)
    {
        return completedPuzzles.Contains(puzzleId);
    }
}
