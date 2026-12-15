using UnityEngine;

public class Puzzle4KeypadButton : MonoBehaviour
{
    [SerializeField] private Puzzle4KeypadManager keypadManager;
    [SerializeField, Range(0, 9)] private int digit;

    private void OnMouseDown()
    {
        if (keypadManager == null)
        {
            Debug.LogError($"Keypad manager is not assigned on {name}.", this);
            return;
        }

        keypadManager.EnterDigit(digit);
    }
}
