using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

namespace HorrorEscape.Puzzle2
{
    public class BuriedScaleManager : MonoBehaviour
    {
        [Header("Scale Configuration")]
        public int leftPanWeight = 7;
        public int rightPanWeight = 0;
        public float maxTiltAngle = 22f;
        public float tiltSmoothSpeed = 4.5f;

        [Header("Visual & Audio References")]
        public Transform beamPivot;
        public Transform leftPanAnchor;
        public Transform rightPanAnchor;
        public Transform leftPanVisual;
        public Transform rightPanVisual;
        public Light coreIndicatorLight;
        public Renderer coreSymbolRenderer;
        public Color unbalancedColor = new Color(0.75f, 0.2f, 0.1f);
        public Color solvedColor = new Color(0.2f, 0.9f, 0.85f);
        public AudioSource audioSource;
        public AudioClip placeWeightClip;
        public AudioClip solveChimeClip;

        [Header("Solve State")]
        public bool isSolved;
        public float requiredHoldSeconds = 1.0f;
        public UnityEvent onPuzzleSolved;

        private float _balanceTimer;

        private void Start()
        {
            UpdateIndicatorVisuals(false);

            // Stop the scale pans from blocking clicks on weights.
            if (leftPanVisual != null)
            {
                Collider leftCollider = leftPanVisual.GetComponent<Collider>();
                if (leftCollider != null)
                    leftCollider.enabled = false;
            }

            if (rightPanVisual != null)
            {
                Collider rightCollider = rightPanVisual.GetComponent<Collider>();
                if (rightCollider != null)
                    rightCollider.enabled = false;
            }
        }

        private void Update()
        {
            if (beamPivot != null)
            {
                int diff = rightPanWeight - leftPanWeight;
                float normalized = Mathf.Clamp(diff / 8f, -1f, 1f);
                float targetAngleZ = -normalized * maxTiltAngle;
                beamPivot.localRotation = Quaternion.Lerp(
                    beamPivot.localRotation,
                    Quaternion.Euler(0f, 0f, targetAngleZ),
                    Time.deltaTime * tiltSmoothSpeed
                );
            }

            if (leftPanVisual != null && leftPanAnchor != null)
            {
                leftPanVisual.position = leftPanAnchor.position;
                leftPanVisual.rotation = Quaternion.identity;
            }

            if (rightPanVisual != null && rightPanAnchor != null)
            {
                rightPanVisual.position = rightPanAnchor.position;
                rightPanVisual.rotation = Quaternion.identity;
            }

            if (isSolved) return;

            if (leftPanWeight > 0 && leftPanWeight == rightPanWeight)
            {
                _balanceTimer += Time.deltaTime;
                if (_balanceTimer >= requiredHoldSeconds)
                {
                    CompletePuzzle();
                }
            }
            else
            {
                _balanceTimer = 0f;
            }
        }

        public void ToggleWeight(BuriedWeightItem item)
        {
            if (isSolved || item == null) return;

            item.isPlacedOnScale = !item.isPlacedOnScale;
            rightPanWeight += item.isPlacedOnScale ? item.weightValue : -item.weightValue;
            rightPanWeight = Mathf.Max(0, rightPanWeight);
            item.UpdatePlacement();

            if (audioSource != null && placeWeightClip != null)
            {
                audioSource.PlayOneShot(placeWeightClip);
            }
        }

        private void CompletePuzzle()
        {
            isSolved = true;

            UpdateIndicatorVisuals(true);

            if (audioSource != null && solveChimeClip != null)
            {
                audioSource.PlayOneShot(solveChimeClip);
            }

            Debug.Log("[Puzzle2 - The Buried] Scales balanced! Puzzle Solved.");

            // Mark Puzzle2 as completed.
            PuzzleProgress.CompletePuzzle("P2");

            // Trigger any configured completion events.
            onPuzzleSolved?.Invoke();

            // Return to the main scene.
            SceneManager.LoadScene("SampleScene");
        }

        private void UpdateIndicatorVisuals(bool solved)
        {
            Color activeColor = solved ? solvedColor : unbalancedColor;
            if (coreIndicatorLight != null)
            {
                coreIndicatorLight.color = activeColor;
                coreIndicatorLight.intensity = solved ? 4.5f : 1.8f;
            }
            if (coreSymbolRenderer != null && coreSymbolRenderer.material != null)
            {
                coreSymbolRenderer.material.color = activeColor;
            }
        }

        private void OnGUI()
        {
            GUI.Box(new Rect(16, 16, 340, 118), "THE BURIED — Scale of Judgment");
            GUI.Label(new Rect(28, 42, 320, 22), $"Left Pan (Fixed): {leftPanWeight}   |   Right Pan: {rightPanWeight}");
            GUI.Label(new Rect(28, 64, 320, 22), "Click primitive weights [1, 2, 3, 4] to place/remove.");
            string status = isSolved ? "STATUS: BALANCED (SOLVED!)" : "STATUS: Unbalanced — Make Right Pan = 7";
            GUI.Label(new Rect(28, 88, 320, 22), status);
        }
    }
}
