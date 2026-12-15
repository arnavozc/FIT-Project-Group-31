using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Puzzle4KeypadManager : MonoBehaviour
{
    [SerializeField] private int[] correctCode = { 1, 2, 3 };
    [SerializeField] private TextMesh[] digitDisplays = new TextMesh[3];
    [SerializeField] private Renderer[] indicatorLights = new Renderer[3];
    [SerializeField] private Material lightOffMaterial;
    [SerializeField] private Material lightGreenMaterial;
    [SerializeField] private Material lightRedMaterial;
    [SerializeField] private float incorrectResetDelay = 0.8f;
    [SerializeField] private bool isSolved;

    private int nextDigitIndex;
    private bool isResetting;
    private bool configurationIsValid;

    public bool IsSolved => isSolved;

    private void Awake()
    {
        configurationIsValid = ValidateConfiguration();
        if (!configurationIsValid)
        {
            enabled = false;
            return;
        }

        ResetDisplayAndLights();
    }

    private IEnumerator ReturnToSampleScene()
    {
        yield return new WaitForSeconds(0.7f);

        UnityEngine.SceneManagement.SceneManager.LoadScene("SampleScene");
    }

    public void EnterDigit(int digit)
    {
        if (!configurationIsValid || isSolved || isResetting)
        {
            return;
        }

        if (digit < 0 || digit > 9)
        {
            Debug.LogError("Puzzle4 keypad digits must be between 0 and 9.", this);
            return;
        }

        if (digit == correctCode[nextDigitIndex])
        {
            digitDisplays[nextDigitIndex].text = digit.ToString();
            indicatorLights[nextDigitIndex].sharedMaterial = lightGreenMaterial;
            nextDigitIndex++;

            if (nextDigitIndex == correctCode.Length)
            {
                isSolved = true;
                Debug.Log("Puzzle4 Solved!", this);
                PuzzleProgress.CompletePuzzle("P3");
                StartCoroutine(ReturnToSampleScene());
            }

            return;
        }

        //indicatorLights[nextDigitIndex].sharedMaterial = lightRedMaterial;
        StartCoroutine(ResetAfterIncorrectEntry());
    }

    private bool ValidateConfiguration()
    {
        if (correctCode == null || correctCode.Length != 3)
        {
            Debug.LogError("Puzzle4 correctCode must contain exactly three digits.", this);
            return false;
        }

        for (int i = 0; i < correctCode.Length; i++)
        {
            if (correctCode[i] < 0 || correctCode[i] > 9)
            {
                Debug.LogError($"Puzzle4 correctCode element {i} must be between 0 and 9.", this);
                return false;
            }
        }

        if (digitDisplays == null || digitDisplays.Length != 3)
        {
            Debug.LogError("Puzzle4 requires exactly three digit display slots.", this);
            return false;
        }

        if (indicatorLights == null || indicatorLights.Length != 3)
        {
            Debug.LogError("Puzzle4 requires exactly three indicator lights.", this);
            return false;
        }

        for (int i = 0; i < 3; i++)
        {
            if (digitDisplays[i] == null || indicatorLights[i] == null)
            {
                Debug.LogError($"Puzzle4 display slot and indicator light {i + 1} must be assigned.", this);
                return false;
            }
        }

        if (lightOffMaterial == null || lightGreenMaterial == null || lightRedMaterial == null)
        {
            Debug.LogError("Puzzle4 off, green, and red light materials must all be assigned.", this);
            return false;
        }

        if (incorrectResetDelay <= 0f)
        {
            Debug.LogError("Puzzle4 incorrectResetDelay must be greater than zero.", this);
            return false;
        }

        return true;
    }

/*
    private IEnumerator ResetAfterIncorrectEntry()
    {
        isResetting = true;
        yield return new WaitForSeconds(incorrectResetDelay);
        ResetDisplayAndLights();
    } */

    private IEnumerator ResetAfterIncorrectEntry()
    {
        isResetting = true;

        // Turn all three lights red.
        for (int i = 0; i < 3; i++)
        {
            indicatorLights[i].sharedMaterial = lightRedMaterial;
        }

        // Keep them red briefly.
        yield return new WaitForSeconds(incorrectResetDelay);

        // Reset the keypad and turn all lights off.
        ResetDisplayAndLights();
    }

    private void ResetDisplayAndLights()
    {
        nextDigitIndex = 0;
        isResetting = false;
        isSolved = false;

        for (int i = 0; i < 3; i++)
        {
            digitDisplays[i].text = string.Empty;
            indicatorLights[i].sharedMaterial = lightOffMaterial;
        }
    }
}
