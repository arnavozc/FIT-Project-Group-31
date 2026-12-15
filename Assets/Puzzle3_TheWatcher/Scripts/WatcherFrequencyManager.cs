using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

namespace HorrorEscape.Puzzle3
{
    [RequireComponent(typeof(LineRenderer))]
    public class WatcherFrequencyManager : MonoBehaviour
    {
        [Header("Frequency Tuning")]
        [Range(40f, 400f)] public float currentFrequency = 95f;
        [Range(40f, 400f)] public float targetFrequency = 265f;
        public float minFrequency = 40f;
        public float maxFrequency = 400f;
        public float tuneSpeed = 90f;
        public float matchTolerance = 6f;

        [Header("Wave Visuals")]
        public float waveWidth = 1.35f;
        public float waveHeight = 0.35f;
        public int samplePoints = 90;
        public LineRenderer playerWaveLine;
        public LineRenderer targetWaveLine;
        public Transform eyePupilTransform;
        public Light watcherEyeLight;
        public Color searchingColor = new Color(0.95f, 0.45f, 0.1f);
        public Color lockedColor = new Color(0.2f, 1.0f, 0.45f);

        [Header("Audio")]
        public bool enableProceduralTone = true;
        private float _audioPhase;
        private float _sampleRate = 44100f;

        [Header("Solve State")]
        public bool isSolved;
        public float holdToLockSeconds = 1.5f;
        public UnityEvent onPuzzleSolved;

        private float _lockProgress;

        private void Awake()
        {
            _sampleRate = AudioSettings.outputSampleRate;
            if (playerWaveLine == null) playerWaveLine = GetComponent<LineRenderer>();
        }

        private void Start()
        {
            SetupLine(playerWaveLine, searchingColor, 0.045f);
            if (targetWaveLine != null)
            {
                SetupLine(targetWaveLine, new Color(0.35f, 0.65f, 0.55f, 0.7f), 0.03f);
            }
        }

        private void SetupLine(LineRenderer lr, Color color, float width)
        {
            if (lr == null) return;
            lr.useWorldSpace = false;
            lr.positionCount = samplePoints;
            lr.startWidth = width;
            lr.endWidth = width;
            lr.startColor = color;
            lr.endColor = color;
        }

        private void Update()
        {
            if (!isSolved)
            {
                float dir = 0f;
                if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow) || Input.GetKey(KeyCode.Q)) dir -= 1f;
                if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow) || Input.GetKey(KeyCode.E)) dir += 1f;

                float fineMult = Input.GetKey(KeyCode.LeftShift) ? 0.3f : 1.0f;
                currentFrequency = Mathf.Clamp(
                    currentFrequency + dir * tuneSpeed * fineMult * Time.deltaTime,
                    minFrequency,
                    maxFrequency
                );
            }

            float diff = Mathf.Abs(currentFrequency - targetFrequency);
            float proximity = 1f - Mathf.Clamp01(diff / 120f);
            bool inRange = diff <= matchTolerance;

            UpdateWave(targetWaveLine, targetFrequency, 0f);
            UpdateWave(playerWaveLine, currentFrequency, (1f - proximity) * 0.25f);

            if (!isSolved)
            {
                if (inRange)
                {
                    _lockProgress += Time.deltaTime;
                    if (_lockProgress >= holdToLockSeconds)
                    {
                        CompletePuzzle();
                    }
                }
                else
                {
                    _lockProgress = Mathf.Max(0f, _lockProgress - Time.deltaTime * 1.5f);
                }

                UpdateEyeFeedback(proximity);
            }
        }

        private void UpdateWave(LineRenderer lr, float freq, float jitter)
        {
            if (lr == null) return;
            float cycles = freq / 35f;
            float halfW = waveWidth * 0.5f;

            for (int i = 0; i < samplePoints; i++)
            {
                float t = i / (float)(samplePoints - 1);
                float x = Mathf.Lerp(-halfW, halfW, t);
                float envelope = Mathf.Sin(t * Mathf.PI);
                float noise = jitter > 0.001f ? Random.Range(-jitter, jitter) : 0f;
                float y = (Mathf.Sin((t * cycles * Mathf.PI * 2f) + Time.time * 4f) + noise) * waveHeight * envelope;
                lr.SetPosition(i, new Vector3(x, y, -0.02f));
            }
        }

        private void UpdateEyeFeedback(float proximity)
        {
            Color col = Color.Lerp(searchingColor, lockedColor, proximity);
            if (playerWaveLine != null)
            {
                playerWaveLine.startColor = col;
                playerWaveLine.endColor = col;
            }
            if (watcherEyeLight != null)
            {
                watcherEyeLight.color = col;
                watcherEyeLight.intensity = Mathf.Lerp(1.2f, 4.5f, proximity);
            }
            if (eyePupilTransform != null)
            {
                float xOffset = ((currentFrequency - targetFrequency) / (maxFrequency - minFrequency)) * 0.45f;
                eyePupilTransform.localPosition = new Vector3(xOffset, 0f, -0.55f);
            }
        }

        
        private void CompletePuzzle()
        {
            isSolved = true;
            currentFrequency = targetFrequency;

            UpdateEyeFeedback(1f);

            if (eyePupilTransform != null)
            {
                eyePupilTransform.localPosition =
                    new Vector3(0f, 0f, -0.55f);
            }

            Debug.Log("[Puzzle3 - The Watcher] Puzzle Solved!");

            // Record P1 as completed
            PuzzleProgress.CompletePuzzle("P1");

            // Trigger any existing puzzle completion events
            onPuzzleSolved?.Invoke();

            // Return to the main escape room
            SceneManager.LoadScene("SampleScene");
        }


        private void OnAudioFilterRead(float[] data, int channels)
        {
            if (!enableProceduralTone) return;
            float diff = Mathf.Abs(currentFrequency - targetFrequency);
            float staticAmp = isSolved ? 0f : Mathf.Clamp01(diff / 150f) * 0.04f;
            float toneAmp = isSolved ? 0.03f : 0.05f;

            for (int i = 0; i < data.Length; i += channels)
            {
                _audioPhase += (currentFrequency * 2f * Mathf.PI) / _sampleRate;
                if (_audioPhase > Mathf.PI * 2f) _audioPhase -= Mathf.PI * 2f;

                float val = Mathf.Sin(_audioPhase) * toneAmp;
                if (staticAmp > 0f)
                {
                    val += (((float)new System.Random().NextDouble() * 2f) - 1f) * staticAmp;
                }
                for (int c = 0; c < channels; c++)
                {
                    data[i + c] = val;
                }
            }
        }

        private void OnGUI()
        {
            GUI.Box(new Rect(16, 16, 360, 125), "THE WATCHER — Frequency Tuner");
            GUI.Label(new Rect(28, 42, 340, 22), $"Current: {currentFrequency:F1} Hz   |   Target: {targetFrequency:F1} Hz");
            GUI.Label(new Rect(28, 64, 340, 22), "Hold [A/D] or [Left/Right] to tune ([Shift] = fine).");
            float pct = Mathf.Clamp01(_lockProgress / holdToLockSeconds) * 100f;
            string status = isSolved ? "STATUS: LOCKED IN (SOLVED!)" : $"STATUS: Match the reference wave... Lock: {pct:F0}%";
            GUI.Label(new Rect(28, 90, 340, 22), status);
        }
    }
}
