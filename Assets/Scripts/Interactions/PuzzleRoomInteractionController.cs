
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PuzzleRoomInteractionController : MonoBehaviour
{
    public GameObject prompt;
    public Text promptText;

    [SerializeField] private GameObject startingNotePanel;
    [SerializeField] private Text startingNoteText;
    [SerializeField] private Button closeStartingNoteButton;
    [SerializeField] private GameObject gameOverPanel;
    [SerializeField] private Button restartButton;

    private PuzzleRoomInteractionZone currentZone;

    private const string StartingNoteContent =
        "THREE ROOMS\n\n" +
        "Three rooms. Three names.\n\n" +
        "The Night watches.\n\n" +
        "The Buried remembers.\n\n" +
        "The Watcher sees.\n\n" +
        "Each room holds a mark.\n\n" +
        "Find all three. Remember what you see.\n\n" +
        "The order is hidden.";

    private void Start()
    {
        Time.timeScale = 1f;

        if (prompt == null || promptText == null ||
            startingNotePanel == null || startingNoteText == null ||
            closeStartingNoteButton == null || gameOverPanel == null ||
            restartButton == null)
        {
            Debug.LogError("Assign all interaction UI references.", this);
            enabled = false;
            return;
        }

        promptText.text = "[E] Interact";

        prompt.SetActive(false);
        startingNotePanel.SetActive(false);
        gameOverPanel.SetActive(false);

        closeStartingNoteButton.onClick.AddListener(CloseStartingNote);
        restartButton.onClick.AddListener(RestartScene);
    }

    private void Update()
    {
        if (currentZone != null &&
            !IsBlockingInteraction &&
            Input.GetKeyDown(KeyCode.E))
        {
            InteractWith(currentZone);
        }
    }

    public void EnterZone(PuzzleRoomInteractionZone zone)
    {
        if (zone == null)
            return;

        currentZone = zone;

        Debug.Log("Entered interaction zone: " + zone.roomId);

        if (!IsBlockingInteraction)
            prompt.SetActive(true);
    }

    public void ExitZone(PuzzleRoomInteractionZone zone)
    {
        if (zone == null)
            return;

        Debug.Log("Exited interaction zone: " + zone.roomId);

        if (currentZone == zone)
        {
            currentZone = null;
            prompt.SetActive(false);
        }
    }

    private bool IsBlockingInteraction =>
        startingNotePanel.activeSelf || gameOverPanel.activeSelf;

    private void InteractWith(PuzzleRoomInteractionZone zone)
    {
        if (zone.interactionId == "START_NOTE")
        {
            startingNoteText.text = StartingNoteContent;
            startingNotePanel.SetActive(true);
            prompt.SetActive(false);

            Debug.Log("Starting note opened.");
        }
        else if (zone.interactionId == "ROOM_ENTRANCE")
        {
            Debug.Log("Interacted with room: " + zone.roomId);

            // Room interactions will be connected to their puzzles later.
            // Exploring P1, P2 and P3 should NOT cause Game Over.
        }
    }

    private void CloseStartingNote()
    {
        startingNotePanel.SetActive(false);

        if (currentZone != null)
            prompt.SetActive(true);
    }

    private void RestartScene()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
