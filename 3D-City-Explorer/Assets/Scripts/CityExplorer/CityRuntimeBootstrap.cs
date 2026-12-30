using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace CityExplorer
{
    public class CityRuntimeBootstrap : MonoBehaviour
    {
        private CityPlayerController player;
        private Camera gameCamera;
        private Transform cameraPivot;
        private bool firstPerson;
        private Canvas canvas;

        private void Start()
        {
            BuildCity();
            BuildPlayer();
            BuildCamera();
            BuildInterface();
        }

        private void LateUpdate()
        {
            if (player == null || cameraPivot == null || gameCamera == null) return;

            Vector3 target = player.transform.position + Vector3.up * (firstPerson ? 1.55f : 1.35f);
            cameraPivot.position = target;
            cameraPivot.rotation = player.transform.rotation;
            if (firstPerson)
            {
                gameCamera.transform.localPosition = Vector3.zero;
                gameCamera.transform.localRotation = Quaternion.identity;
            }
            else
            {
                gameCamera.transform.localPosition = new Vector3(0f, 1.0f, -5.2f);
                gameCamera.transform.localRotation = Quaternion.Euler(12f, 0f, 0f);
            }
        }

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.C)) ToggleCamera();
        }

        private void BuildCity()
        {
            CreatePrimitive(PrimitiveType.Plane, "City Ground", new Vector3(0f, -0.12f, 0f), new Vector3(24f, 1f, 24f), new Color(0.27f, 0.36f, 0.29f));

            // Main crossing roads.
            CreatePrimitive(PrimitiveType.Cube, "North-South Road", new Vector3(0f, -0.035f, 0f), new Vector3(9f, 0.08f, 220f), new Color(0.12f, 0.13f, 0.15f));
            CreatePrimitive(PrimitiveType.Cube, "East-West Road", new Vector3(0f, -0.025f, 0f), new Vector3(220f, 0.08f, 9f), new Color(0.12f, 0.13f, 0.15f));

            for (int i = -5; i <= 5; i++)
            {
                if (i == 0) continue;
                float p = i * 18f;
                CreatePrimitive(PrimitiveType.Cube, "Street", new Vector3(p, -0.035f, 0f), new Vector3(5.5f, 0.08f, 220f), new Color(0.15f, 0.16f, 0.18f));
                CreatePrimitive(PrimitiveType.Cube, "Street", new Vector3(0f, -0.035f, p), new Vector3(220f, 0.08f, 5.5f), new Color(0.15f, 0.16f, 0.18f));
            }

            // Sidewalks along the main avenue.
            for (int side = -1; side <= 1; side += 2)
            {
                CreatePrimitive(PrimitiveType.Cube, "Sidewalk", new Vector3(side * 5.5f, 0.02f, 0f), new Vector3(2f, 0.18f, 220f), new Color(0.55f, 0.56f, 0.53f));
                CreatePrimitive(PrimitiveType.Cube, "Sidewalk", new Vector3(0f, 0.02f, side * 5.5f), new Vector3(220f, 0.18f, 2f), new Color(0.55f, 0.56f, 0.53f));
            }

            // A deterministic grid of varied low-poly buildings.
            System.Random random = new System.Random(17);
            for (int x = -5; x <= 5; x++)
            for (int z = -5; z <= 5; z++)
            {
                if (Mathf.Abs(x) <= 1 && Mathf.Abs(z) <= 1) continue;
                if (random.NextDouble() < 0.16) continue;

                float px = x * 18f + (float)(random.NextDouble() * 4.0 - 2.0);
                float pz = z * 18f + (float)(random.NextDouble() * 4.0 - 2.0);
                float width = 7f + (float)random.NextDouble() * 4f;
                float depth = 7f + (float)random.NextDouble() * 4f;
                float height = 8f + (float)random.NextDouble() * 34f;
                Color tint = Color.Lerp(new Color(0.38f, 0.48f, 0.58f), new Color(0.78f, 0.72f, 0.58f), (float)random.NextDouble());

                GameObject building = CreatePrimitive(PrimitiveType.Cube, "City Building", new Vector3(px, height * 0.5f, pz), new Vector3(width, height, depth), tint);
                building.isStatic = true;

                // Simple contrasting roof cap gives the skyline a little variety.
                if (height > 27f)
                    CreatePrimitive(PrimitiveType.Cube, "Roof Detail", new Vector3(px, height + 0.35f, pz), new Vector3(width * 0.45f, 0.7f, depth * 0.45f), new Color(0.22f, 0.27f, 0.32f));
            }

            // Street lamps at regular intervals.
            for (int z = -90; z <= 90; z += 30)
            {
                CreatePrimitive(PrimitiveType.Cylinder, "Street Lamp Pole", new Vector3(7f, 2.2f, z), new Vector3(0.08f, 2.2f, 0.08f), new Color(0.18f, 0.19f, 0.2f));
                CreatePrimitive(PrimitiveType.Cube, "Street Lamp Head", new Vector3(7f, 4.4f, z), new Vector3(0.8f, 0.12f, 0.25f), new Color(0.95f, 0.84f, 0.55f));
            }

            GameObject sunObject = new GameObject("City Sun");
            Light sun = sunObject.AddComponent<Light>();
            sun.type = LightType.Directional;
            sun.intensity = 1.15f;
            sun.transform.rotation = Quaternion.Euler(48f, -32f, 0f);

            RenderSettings.ambientLight = new Color(0.62f, 0.66f, 0.72f);
            RenderSettings.fog = true;
            RenderSettings.fogColor = new Color(0.68f, 0.75f, 0.82f);
            RenderSettings.fogMode = FogMode.Linear;
            RenderSettings.fogStartDistance = 90f;
            RenderSettings.fogEndDistance = 230f;
        }

        private void BuildPlayer()
        {
            GameObject actor = new GameObject("Player");
            actor.transform.position = new Vector3(0f, 1.2f, -3f);
            CharacterController controller = actor.AddComponent<CharacterController>();
            controller.height = 1.8f;
            controller.radius = 0.36f;
            controller.center = new Vector3(0f, 0.9f, 0f);

            GameObject body = CreatePrimitive(PrimitiveType.Capsule, "Player Visual", new Vector3(0f, 0f, 0f), Vector3.one, new Color(0.12f, 0.42f, 0.78f));
            body.transform.SetParent(actor.transform, false);
            body.transform.localPosition = new Vector3(0f, 0.9f, 0f);
            body.transform.localScale = new Vector3(0.72f, 0.9f, 0.72f);
            Destroy(body.GetComponent<Collider>());

            GameObject head = CreatePrimitive(PrimitiveType.Sphere, "Player Head", Vector3.zero, Vector3.one * 0.42f, new Color(0.78f, 0.61f, 0.46f));
            head.transform.SetParent(actor.transform, false);
            head.transform.localPosition = new Vector3(0f, 1.72f, 0f);
            Destroy(head.GetComponent<Collider>());

            player = actor.AddComponent<CityPlayerController>();
        }

        private void BuildCamera()
        {
            GameObject pivot = new GameObject("Camera Pivot");
            cameraPivot = pivot.transform;
            gameCamera = new GameObject("Main Camera").AddComponent<Camera>();
            gameCamera.tag = "MainCamera";
            gameCamera.transform.SetParent(cameraPivot, false);
            gameCamera.transform.localPosition = new Vector3(0f, 1f, -5.2f);
            gameCamera.transform.localRotation = Quaternion.Euler(12f, 0f, 0f);
            gameCamera.fieldOfView = 68f;
            gameCamera.gameObject.AddComponent<AudioListener>();
            player.Initialize(null, gameCamera.transform);
        }

        private void BuildInterface()
        {
            if (FindObjectOfType<EventSystem>() == null)
            {
                GameObject events = new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));
            }

            GameObject canvasObject = new GameObject("Mobile HUD", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            canvas = canvasObject.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            CanvasScaler scaler = canvasObject.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 0.5f;

            Text title = CreateText("CITY EXPLORER", new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -45f), new Vector2(700f, 70f), 38, TextAnchor.MiddleCenter);
            title.fontStyle = FontStyle.Bold;

            Text hint = CreateText("Explore the city  •  Move / Run / Jump  •  CAMERA to switch view", new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -92f), new Vector2(900f, 48f), 22, TextAnchor.MiddleCenter);
            hint.color = new Color(0.9f, 0.94f, 1f, 0.9f);

            GameObject joystickBase = CreatePanel("Joystick Base", new Vector2(0f, 0f), new Vector2(0f, 0f), new Vector2(150f, 145f), new Vector2(190f, 190f), new Color(0.05f, 0.08f, 0.12f, 0.42f));
            GameObject handle = CreatePanel("Joystick Handle", new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(82f, 82f), new Color(0.75f, 0.86f, 1f, 0.75f));
            handle.transform.SetParent(joystickBase.transform, false);
            VirtualJoystick virtualJoystick = joystickBase.AddComponent<VirtualJoystick>();
            typeof(VirtualJoystick).GetField("handle", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance).SetValue(virtualJoystick, handle.GetComponent<RectTransform>());
            player.Initialize(virtualJoystick, gameCamera.transform);

            GameObject run = CreateButton("RUN", new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(-280f, 145f), new Vector2(155f, 80f));
            HoldActionButton runAction = run.AddComponent<HoldActionButton>();
            runAction.player = player;

            GameObject jump = CreateButton("JUMP", new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(-115f, 235f), new Vector2(155f, 80f));
            HoldActionButton jumpAction = jump.AddComponent<HoldActionButton>();
            jumpAction.player = player;
            jumpAction.jumpOnPress = true;

            GameObject cameraButton = CreateButton("CAMERA", new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-145f, -65f), new Vector2(190f, 72f));
            cameraButton.GetComponent<Button>().onClick.AddListener(ToggleCamera);
        }

        private void ToggleCamera()
        {
            firstPerson = !firstPerson;
            if (gameCamera != null)
                gameCamera.transform.localPosition = firstPerson ? Vector3.zero : new Vector3(0f, 1f, -5.2f);

            if (player != null)
            {
                Renderer[] visuals = player.GetComponentsInChildren<Renderer>();
                foreach (Renderer visual in visuals)
                    visual.enabled = !firstPerson;
            }
        }

        private GameObject CreatePrimitive(PrimitiveType type, string objectName, Vector3 position, Vector3 scale, Color color)
        {
            GameObject item = GameObject.CreatePrimitive(type);
            item.name = objectName;
            item.transform.position = position;
            item.transform.localScale = scale;
            Renderer renderer = item.GetComponent<Renderer>();
            if (renderer != null)
            {
                Material material = new Material(Shader.Find("Standard"));
                material.color = color;
                renderer.sharedMaterial = material;
            }
            return item;
        }

        private GameObject CreatePanel(string objectName, Vector2 anchorMin, Vector2 anchorMax, Vector2 position, Vector2 size, Color color)
        {
            GameObject item = new GameObject(objectName, typeof(RectTransform), typeof(Image));
            RectTransform rect = item.GetComponent<RectTransform>();
            rect.SetParent(canvas.transform, false);
            rect.anchorMin = anchorMin;
            rect.anchorMax = anchorMax;
            rect.anchoredPosition = position;
            rect.sizeDelta = size;
            item.GetComponent<Image>().color = color;
            return item;
        }

        private GameObject CreateButton(string label, Vector2 anchorMin, Vector2 anchorMax, Vector2 position, Vector2 size)
        {
            GameObject item = CreatePanel(label + " Button", anchorMin, anchorMax, position, size, new Color(0.04f, 0.12f, 0.2f, 0.78f));
            Button button = item.AddComponent<Button>();
            ColorBlock colors = button.colors;
            colors.highlightedColor = new Color(0.16f, 0.42f, 0.62f, 0.9f);
            colors.pressedColor = new Color(0.25f, 0.55f, 0.78f, 1f);
            button.colors = colors;

            Text text = CreateText(label, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, size, 24, TextAnchor.MiddleCenter, item.transform);
            text.fontStyle = FontStyle.Bold;
            return item;
        }

        private Text CreateText(string value, Vector2 anchorMin, Vector2 anchorMax, Vector2 position, Vector2 size, int fontSize, TextAnchor alignment, Transform parent = null)
        {
            GameObject item = new GameObject("Text - " + value, typeof(RectTransform), typeof(Text));
            RectTransform rect = item.GetComponent<RectTransform>();
            rect.SetParent(parent != null ? parent : canvas.transform, false);
            rect.anchorMin = anchorMin;
            rect.anchorMax = anchorMax;
            rect.anchoredPosition = position;
            rect.sizeDelta = size;
            Text text = item.GetComponent<Text>();
            text.text = value;
            text.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
            text.fontSize = fontSize;
            text.alignment = alignment;
            text.color = Color.white;
            text.horizontalOverflow = HorizontalWrapMode.Overflow;
            text.verticalOverflow = VerticalWrapMode.Overflow;
            return text;
        }
    }
}
