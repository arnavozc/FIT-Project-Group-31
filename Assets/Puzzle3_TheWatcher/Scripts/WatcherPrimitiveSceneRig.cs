using UnityEngine;
using UnityEngine.SceneManagement;

namespace HorrorEscape.Puzzle3
{
    public class WatcherPrimitiveSceneRig : MonoBehaviour
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void RegisterSceneLoader()
        {
            SceneManager.sceneLoaded += OnSceneLoaded;
        }

        private static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            if (scene.name != "Puzzle3")
                return;

            Debug.Log("Puzzle3 loaded! Creating Watcher puzzle.");

            if (FindFirstObjectByType<WatcherFrequencyManager>() != null)
                return;

            GameObject rigObj = new GameObject("Puzzle3_RuntimePrimitiveRig");

            rigObj.AddComponent<WatcherPrimitiveSceneRig>().BuildPrimitives();
        }

        public void BuildPrimitives()
        {
            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.06f, 0.07f, 0.08f);
            RenderSettings.fog = true;
            RenderSettings.fogColor = new Color(0.02f, 0.025f, 0.03f);
            RenderSettings.fogDensity = 0.045f;

            Camera mainCam = Camera.main;
            if (mainCam == null)
            {
                GameObject camObj = new GameObject("Puzzle3Camera");
                camObj.tag = "MainCamera";
                mainCam = camObj.AddComponent<Camera>();
                camObj.AddComponent<AudioListener>();
            }
            mainCam.clearFlags = CameraClearFlags.SolidColor;
            mainCam.backgroundColor = new Color(0.02f, 0.025f, 0.03f);
            mainCam.transform.position = new Vector3(0f, 1.85f, -4.4f);
            mainCam.transform.LookAt(new Vector3(0f, 1.65f, 0f));

            Material consoleMat = MakeMaterial(new Color(0.16f, 0.18f, 0.19f), 0.65f);
            Material screenMat = MakeMaterial(new Color(0.03f, 0.06f, 0.05f), 0.1f);
            Material eyeMat = MakeMaterial(new Color(0.85f, 0.85f, 0.8f), 0.0f);
            Material pupilMat = MakeMaterial(new Color(0.05f, 0.05f, 0.05f), 0.2f);

            GameObject spotObj = new GameObject("WatcherSpotLight");
            Light spot = spotObj.AddComponent<Light>();
            spot.type = LightType.Spot;
            spot.range = 15f;
            spot.spotAngle = 60f;
            spot.intensity = 4.0f;
            spotObj.transform.position = new Vector3(0f, 5.2f, -1.5f);
            spotObj.transform.LookAt(new Vector3(0f, 1.6f, 0f));

            GameObject root = new GameObject("WatcherFrequencyPuzzleRoot");
            root.transform.SetParent(transform);
            root.transform.position = new Vector3(0f, 1.5f, 0f);

            GameObject body = GameObject.CreatePrimitive(PrimitiveType.Cube);
            body.name = "PrimitiveConsoleBody";
            body.transform.SetParent(root.transform);
            body.transform.localScale = new Vector3(4.0f, 2.2f, 0.7f);
            body.GetComponent<Renderer>().sharedMaterial = consoleMat;

            GameObject screen = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            screen.name = "PrimitiveScopeDisc";
            screen.transform.SetParent(root.transform);
            screen.transform.localPosition = new Vector3(0f, -0.15f, -0.36f);
            screen.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
            screen.transform.localScale = new Vector3(1.55f, 0.04f, 1.55f);
            screen.GetComponent<Renderer>().sharedMaterial = screenMat;

            GameObject eyeSphere = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            eyeSphere.name = "PrimitiveWatcherEye";
            eyeSphere.transform.SetParent(root.transform);
            eyeSphere.transform.localPosition = new Vector3(0f, 0.82f, -0.37f);
            eyeSphere.transform.localScale = new Vector3(0.95f, 0.42f, 0.1f);
            eyeSphere.GetComponent<Renderer>().sharedMaterial = eyeMat;

            GameObject pupil = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            pupil.name = "PrimitiveWatcherPupil";
            pupil.transform.SetParent(eyeSphere.transform);
            pupil.transform.localPosition = new Vector3(0f, 0f, -0.55f);
            pupil.transform.localScale = new Vector3(0.32f, 0.72f, 0.5f);
            pupil.GetComponent<Renderer>().sharedMaterial = pupilMat;

            GameObject waveHost = new GameObject("WatcherWaveController");
            waveHost.transform.SetParent(root.transform);
            waveHost.transform.localPosition = new Vector3(0f, -0.15f, -0.39f);

            LineRenderer playerLr = waveHost.AddComponent<LineRenderer>();
            WatcherFrequencyManager manager = waveHost.AddComponent<WatcherFrequencyManager>();
            manager.playerWaveLine = playerLr;
            manager.eyePupilTransform = pupil.transform;
            manager.waveWidth = 1.35f;
            manager.waveHeight = 0.35f;

            GameObject targetWaveObj = new GameObject("TargetReferenceWave");
            targetWaveObj.transform.SetParent(waveHost.transform);
            targetWaveObj.transform.localPosition = Vector3.zero;
            LineRenderer targetLr = targetWaveObj.AddComponent<LineRenderer>();
            manager.targetWaveLine = targetLr;

            GameObject eyeLightObj = new GameObject("WatcherEyeLight");
            eyeLightObj.transform.SetParent(eyeSphere.transform);
            eyeLightObj.transform.localPosition = new Vector3(0f, 0f, -1.2f);
            Light eyeLight = eyeLightObj.AddComponent<Light>();
            eyeLight.type = LightType.Point;
            eyeLight.range = 4.0f;
            manager.watcherEyeLight = eyeLight;
        }

        private static Material MakeMaterial(Color col, float metallic)
        {
            Shader s = Shader.Find("Universal Render Pipeline/Lit");
            if (s == null) s = Shader.Find("Standard");
            Material m = new Material(s) { color = col };
            if (m.HasProperty("_BaseColor")) m.SetColor("_BaseColor", col);
            if (m.HasProperty("_Metallic")) m.SetFloat("_Metallic", metallic);
            return m;
        }
    }
}
