
using System.Collections;
using UnityEngine;

public sealed class VictoryTrigger : MonoBehaviour
{
    [SerializeField] private GameObject victoryPanel;
    [SerializeField] private PlayerMovement playerMovement;

    private bool victorySequenceStarted;

    private void Awake()
    {
        if (victoryPanel == null || playerMovement == null)
        {
            Debug.LogError("VictoryPanel or PlayerMovement is missing!", this);
            enabled = false;
            return;
        }

        victoryPanel.SetActive(false);
    }

    private void OnTriggerEnter(Collider other)
    {
        // Also support colliders attached to children of the Player.
        CharacterController player =
            other.GetComponent<CharacterController>();

        if (player == null)
            player = other.GetComponentInParent<CharacterController>();

        if (player == null || victorySequenceStarted)
            return;

        Debug.Log("PLAYER ENTERED VICTORY ZONE!");

        victorySequenceStarted = true;
        StartCoroutine(ShowVictoryAfterDelay());
    }

    private IEnumerator ShowVictoryAfterDelay()
    {
        yield return new WaitForSecondsRealtime(1f);

        playerMovement.enabled = false;
        victoryPanel.SetActive(true);

        Debug.Log("VICTORY PANEL ACTIVATED!");
    }
}
