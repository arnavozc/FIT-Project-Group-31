
using UnityEngine;

public class PuzzleRoomInteractionZone : MonoBehaviour
{
    public string roomId;
    public string interactionId;
    public PuzzleRoomInteractionController controller;

    public string RoomId => roomId;

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player"))
            return;

        Debug.Log("PLAYER ENTERED ZONE: " + roomId);

        if (controller != null)
        {
            controller.EnterZone(this);
        }
        else
        {
            Debug.LogError("No interaction controller assigned to " + gameObject.name, this);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag("Player"))
            return;

        Debug.Log("PLAYER LEFT ZONE: " + roomId);

        if (controller != null)
        {
            controller.ExitZone(this);
        }
    }
}
