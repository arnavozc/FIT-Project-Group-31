using UnityEngine;
using UnityEngine.SceneManagement;

namespace HorrorEscape.Puzzle2
{
    public class BuriedPrimitiveSceneRig : MonoBehaviour
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void RegisterSceneLoader()
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
            SceneManager.sceneLoaded += OnSceneLoaded;
        }

        private static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            if (scene.name != "Puzzle2")
                return;

            Debug.Log("Puzzle2 loaded! Creating Buried scale puzzle.");

            if (FindFirstObjectByType<BuriedScaleManager>() != null)
                return;

            GameObject rigObj = new GameObject("Puzzle2_RuntimePrimitiveRig");
            rigObj.AddComponent<BuriedPrimitiveSceneRig>().BuildPrimitives();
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
                GameObject camObj = new GameObject("Puzzle2Camera");
                camObj.tag = "MainCamera";
                mainCam = camObj.AddComponent<Camera>();
                camObj.AddComponent<AudioListener>();
            }
            mainCam.clearFlags = CameraClearFlags.SolidColor;
            mainCam.backgroundColor = new Color(0.02f, 0.025f, 0.03f);
            mainCam.transform.position = new Vector3(0f, 3.1f, -6.2f);
            mainCam.transform.LookAt(new Vector3(0f, 1.35f, 0f));

            Material stoneMat = MakeMaterial(new Color(0.24f, 0.23f, 0.22f), 0.1f);
            Material ironMat = MakeMaterial(new Color(0.15f, 0.13f, 0.12f), 0.75f);
            Material weightMat = MakeMaterial(new Color(0.48f, 0.42f, 0.35f), 0.3f);
            Material coreMat = MakeMaterial(new Color(0.75f, 0.2f, 0.1f), 0.0f);

            GameObject spotObj = new GameObject("VoidSpotLight");
            Light spot = spotObj.AddComponent<Light>();
            spot.type = LightType.Spot;
            spot.range = 18f;
            spot.spotAngle = 65f;
            spot.intensity = 4.5f;
            spotObj.transform.position = new Vector3(0f, 6.5f, -1.2f);
            spotObj.transform.LookAt(new Vector3(0f, 1.2f, 0f));

            GameObject platform = GameObject.CreatePrimitive(PrimitiveType.Cube);
            platform.name = "PrimitiveFloorSlab";
            platform.transform.SetParent(transform);
            platform.transform.position = new Vector3(0f, -0.25f, 0f);
            platform.transform.localScale = new Vector3(9f, 0.5f, 7f);
            platform.GetComponent<Renderer>().sharedMaterial = stoneMat;

            GameObject scaleRoot = new GameObject("BuriedScalePuzzleRoot");
            scaleRoot.transform.SetParent(transform);
            BuriedScaleManager manager = scaleRoot.AddComponent<BuriedScaleManager>();
            manager.leftPanWeight = 7;

            GameObject pedestal = GameObject.CreatePrimitive(PrimitiveType.Cube);
            pedestal.name = "PrimitivePedestal";
            pedestal.transform.SetParent(scaleRoot.transform);
            pedestal.transform.position = new Vector3(0f, 1.0f, 0f);
            pedestal.transform.localScale = new Vector3(0.9f, 2.0f, 0.9f);
            pedestal.GetComponent<Renderer>().sharedMaterial = stoneMat;

            GameObject coreOrb = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            coreOrb.name = "PrimitiveSymbolCore";
            coreOrb.transform.SetParent(pedestal.transform);
            coreOrb.transform.localPosition = new Vector3(0f, 0.1f, -0.52f);
            coreOrb.transform.localScale = new Vector3(0.32f, 0.32f, 0.12f);
            coreOrb.GetComponent<Renderer>().sharedMaterial = coreMat;
            manager.coreSymbolRenderer = coreOrb.GetComponent<Renderer>();

            GameObject coreLightObj = new GameObject("CorePointLight");
            coreLightObj.transform.SetParent(coreOrb.transform);
            coreLightObj.transform.localPosition = new Vector3(0f, 0f, -0.4f);
            Light coreLight = coreLightObj.AddComponent<Light>();
            coreLight.type = LightType.Point;
            coreLight.range = 4.5f;
            manager.coreIndicatorLight = coreLight;

            GameObject beamPivot = new GameObject("ScaleBeamPivot");
            beamPivot.transform.SetParent(scaleRoot.transform, false);
            beamPivot.transform.localPosition = new Vector3(0f, 1.25f, 0f);
            manager.beamPivot = beamPivot.transform;

            GameObject beam = GameObject.CreatePrimitive(PrimitiveType.Cube);
            beam.name = "PrimitiveScaleBeam";
            beam.transform.SetParent(beamPivot.transform, false);
            beam.transform.localPosition = Vector3.zero;
            beam.transform.localRotation = Quaternion.identity;
            beam.transform.localScale = new Vector3(4.2f, 0.14f, 0.22f);
            beam.GetComponent<Renderer>().sharedMaterial = ironMat;

            GameObject leftAnchor = new GameObject("LeftPanAnchor");
            leftAnchor.transform.SetParent(beamPivot.transform, false);
            leftAnchor.transform.localPosition = new Vector3(-1.95f, 0.15f, 0f);
            manager.leftPanAnchor = leftAnchor.transform;

            GameObject rightAnchor = new GameObject("RightPanAnchor");
            rightAnchor.transform.SetParent(beamPivot.transform, false);
            rightAnchor.transform.localPosition = new Vector3(1.95f, 0.15f, 0f);
            manager.rightPanAnchor = rightAnchor.transform;

            GameObject leftPan = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            leftPan.name = "PrimitiveLeftPan";
            leftPan.transform.SetParent(scaleRoot.transform);
            leftPan.transform.position = leftAnchor.transform.position;
            leftPan.transform.localScale = new Vector3(1.25f, 0.08f, 1.25f);
            leftPan.GetComponent<Renderer>().sharedMaterial = ironMat;
            manager.leftPanVisual = leftPan.transform;

            GameObject fixedLeftBlock = GameObject.CreatePrimitive(PrimitiveType.Cube);
            fixedLeftBlock.name = "PrimitiveFixedLeftWeight_7";
            fixedLeftBlock.transform.SetParent(leftPan.transform);
            fixedLeftBlock.transform.localPosition = new Vector3(0f, 3.0f, 0f);
            fixedLeftBlock.transform.localScale = new Vector3(0.45f, 5.0f, 0.45f);
            fixedLeftBlock.GetComponent<Renderer>().sharedMaterial = stoneMat;

            GameObject rightPan = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            rightPan.name = "PrimitiveRightPan";
            rightPan.transform.SetParent(scaleRoot.transform);
            rightPan.transform.position = rightAnchor.transform.position;
            rightPan.transform.localScale = new Vector3(1.25f, 0.08f, 1.25f);
            rightPan.GetComponent<Renderer>().sharedMaterial = ironMat;
            manager.rightPanVisual = rightPan.transform;

            int[] weights = { 1, 2, 3, 4 };
            for (int i = 0; i < weights.Length; i++)
            {
                int w = weights[i];
                GameObject cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
                cube.name = $"PrimitiveWeight_{w}";
                cube.transform.SetParent(transform);
                float sz = 0.28f + (w * 0.08f);
                cube.transform.position = new Vector3(-1.8f + (i * 1.2f), sz * 0.5f, -1.85f);
                cube.transform.localScale = new Vector3(sz, sz, sz);
                cube.GetComponent<Renderer>().sharedMaterial = weightMat;

                GameObject slot = new GameObject($"RightPanSlot_{w}");
                slot.transform.SetParent(rightPan.transform);
                slot.transform.localPosition = new Vector3((i - 1.5f) * 0.22f, 2.5f, 0f);

                BuriedWeightItem item = cube.AddComponent<BuriedWeightItem>();
                item.label = $"Weight {w}";
                item.weightValue = w;
                item.rightPanSlot = slot.transform;
                item.manager = manager;
            }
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
