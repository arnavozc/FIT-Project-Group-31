
using System.Collections;
using UnityEngine;

public sealed class FinalExitDoorController : MonoBehaviour
{
    [SerializeField] private Transform doorPivot;
    [SerializeField] private float openAngleDegrees = -60f;
    [SerializeField] private float openDurationSeconds = 2.5f;

    private bool openingStarted;
    private bool hasOpened;

    public bool HasOpened => hasOpened;

    private void Awake()
    {
        if (doorPivot == null)
            doorPivot = transform;
    }

    public void OpenDoor()
    {
        if (openingStarted)
            return;

        openingStarted = true;
        StartCoroutine(AnimateDoor());
    }

    private IEnumerator AnimateDoor()
    {
        Quaternion startRotation = doorPivot.localRotation;

        Quaternion targetRotation =
            startRotation * Quaternion.Euler(0f, openAngleDegrees, 0f);

        float elapsed = 0f;

        while (elapsed < openDurationSeconds)
        {
            elapsed += Time.deltaTime;

            float t = Mathf.Clamp01(elapsed / openDurationSeconds);
            t = Mathf.SmoothStep(0f, 1f, t);

            doorPivot.localRotation =
                Quaternion.Slerp(startRotation, targetRotation, t);

            yield return null;
        }

        doorPivot.localRotation = targetRotation;
        hasOpened = true;
    }
}
