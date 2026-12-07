using UnityEngine;
using UnityEngine.UI;

namespace Gamekit2D
{
    public sealed class ForestCareProgress : MonoBehaviour
    {
        [SerializeField, Min(1)] private int totalRequired = 3;

        // Variables estáticas para conservar el progreso desde Zone1 hasta Zone4
        public static int CollectedCount { get; private set; } = 0;
        public static int AnimalesAfectados { get; set; } = 0;
        public static int TotalRequiredGlobal { get; private set; } = 3;

        private Text progressLabel;
        private Image progressFill;

        private void Awake()
        {
            totalRequired = Mathf.Max(1, totalRequired);
            TotalRequiredGlobal = totalRequired;
            CreateHud();
            RefreshHud();
        }

        public void Initialize(int requiredItems)
        {
            totalRequired = Mathf.Max(1, requiredItems);
            TotalRequiredGlobal = totalRequired;
            RefreshHud();
        }

        public bool TryRegisterCleanup()
        {
            if (CollectedCount >= totalRequired)
                return false;

            CollectedCount++;
            RefreshHud();
            return true;
        }

        // Llama a este método al iniciar una partida nueva (en la escena Start)
        public static void ReiniciarProgreso()
        {
            CollectedCount = 0;
            AnimalesAfectados = 0;
        }

        private void CreateHud()
        {
            GameObject canvasObject = new GameObject("Forest Care HUD");
            canvasObject.transform.SetParent(transform, false);

            Canvas canvas = canvasObject.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 1000;
            canvasObject.AddComponent<CanvasScaler>().uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            canvasObject.GetComponent<CanvasScaler>().referenceResolution = new Vector2(1920f, 1080f);
            canvasObject.GetComponent<CanvasScaler>().matchWidthOrHeight = 0.5f;
            canvasObject.AddComponent<GraphicRaycaster>();

            GameObject panelObject = CreateUiObject("Panel", canvasObject.transform);
            RectTransform panelRect = panelObject.GetComponent<RectTransform>();
            SetTopLeft(panelRect, new Vector2(24f, -155f), new Vector2(440f, 120f));
            panelObject.AddComponent<Image>().color = new Color(0.025f, 0.055f, 0.045f, 0.94f);

            GameObject labelObject = CreateUiObject("Progress Label", panelObject.transform);
            RectTransform labelRect = labelObject.GetComponent<RectTransform>();
            labelRect.anchorMin = new Vector2(0f, 1f);
            labelRect.anchorMax = new Vector2(1f, 1f);
            labelRect.pivot = new Vector2(0f, 1f);
            labelRect.offsetMin = new Vector2(18f, -55f);
            labelRect.offsetMax = new Vector2(-18f, -10f);
            progressLabel = labelObject.AddComponent<Text>();
            progressLabel.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            progressLabel.fontSize = 28;
            progressLabel.fontStyle = FontStyle.Bold;
            progressLabel.color = Color.white;
            progressLabel.alignment = TextAnchor.MiddleLeft;
            progressLabel.horizontalOverflow = HorizontalWrapMode.Overflow;
            progressLabel.verticalOverflow = VerticalWrapMode.Overflow;


            GameObject trackObject = CreateUiObject("Progress Track", panelObject.transform);
            RectTransform trackRect = trackObject.GetComponent<RectTransform>();
            trackRect.anchorMin = new Vector2(0f, 1f);
            trackRect.anchorMax = new Vector2(1f, 1f);
            trackRect.pivot = new Vector2(0f, 1f);
            trackRect.offsetMin = new Vector2(18f, -98f);
            trackRect.offsetMax = new Vector2(-18f, -68f);
            trackObject.AddComponent<Image>().color = new Color(0.19f, 0.25f, 0.21f, 1f);

            GameObject fillObject = CreateUiObject("Progress Fill", trackObject.transform);
            RectTransform fillRect = fillObject.GetComponent<RectTransform>();
            fillRect.anchorMin = Vector2.zero;
            fillRect.anchorMax = Vector2.one;
            fillRect.offsetMin = new Vector2(3f, 3f);
            fillRect.offsetMax = new Vector2(-3f, -3f);
            progressFill = fillObject.AddComponent<Image>();
            progressFill.color = new Color(0.25f, 0.82f, 0.42f, 1f);
            progressFill.type = Image.Type.Filled;
            progressFill.fillMethod = Image.FillMethod.Horizontal;
            progressFill.fillOrigin = (int)Image.OriginHorizontal.Left;
            progressFill.fillAmount = 0f;
        }

        private static GameObject CreateUiObject(string objectName, Transform parent)
        {
            GameObject uiObject = new GameObject(objectName, typeof(RectTransform));
            uiObject.transform.SetParent(parent, false);
            return uiObject;
        }

        private static void SetTopLeft(RectTransform rect, Vector2 position, Vector2 size)
        {
            rect.anchorMin = new Vector2(0f, 1f);
            rect.anchorMax = new Vector2(0f, 1f);
            rect.pivot = new Vector2(0f, 1f);
            rect.anchoredPosition = position;
            rect.sizeDelta = size;
        }

        private void RefreshHud()
        {
            if (progressLabel == null || progressFill == null)
                return;

            int percentage = Mathf.RoundToInt((float)CollectedCount / totalRequired * 100f);
            progressLabel.text = $"Cuidado del bosque: {CollectedCount}/{totalRequired} ({percentage}%)";
            progressFill.fillAmount = Mathf.Clamp01((float)CollectedCount / totalRequired);
        }
    }
}

