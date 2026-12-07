using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using UnityEngine.EventSystems;

namespace Gamekit2D
{
    public sealed class PantallaMochilaFinal : MonoBehaviour
    {
        [Tooltip("Arrastra aquí el sprite del cartel con tentáculos del 2D Game Kit")]
        [SerializeField] private Sprite fondoCartel;

        [Tooltip("Nombre exacto de la escena inicial para reiniciar (ej. Start o Zone1)")]
        [SerializeField] private string escenaInicial = "Start";

        private bool yaMostrado;

        private void OnTriggerEnter2D(Collider2D collision)
        {
            if (yaMostrado)
                return;

            if (collision.CompareTag("Player"))
            {
                yaMostrado = true;
                MostrarCartelVictoria();
            }
        }

        public void MostrarCartelVictoria()
        {
            int recogidos = ForestCareProgress.CollectedCount;
            int total = ForestCareProgress.TotalRequiredGlobal;
            int animales = ForestCareProgress.AnimalesAfectados;
            int porcentaje = Mathf.RoundToInt((float)recogidos / Mathf.Max(1, total) * 100f);

            // Asegurar que exista un EventSystem para que el botón reciba clics
            if (FindObjectOfType<EventSystem>() == null)
            {
                GameObject eventSystemObj = new GameObject("EventSystem");
                eventSystemObj.AddComponent<EventSystem>();
                eventSystemObj.AddComponent<StandaloneInputModule>();
            }

            // Crear Canvas por encima de toda la interfaz (sortingOrder = 2000)
            GameObject canvasObj = new GameObject("CanvasMochilaRecuperada");
            Canvas canvas = canvasObj.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 2000;

            CanvasScaler scaler = canvasObj.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 0.5f;
            canvasObj.AddComponent<GraphicRaycaster>();

            // Crear imagen del cartel
            GameObject panelObj = new GameObject("CartelFondo", typeof(RectTransform));
            panelObj.transform.SetParent(canvasObj.transform, false);
            Image img = panelObj.AddComponent<Image>();
            if (fondoCartel != null)
                img.sprite = fondoCartel;
            else
                img.color = new Color(0.45f, 0.30f, 0.18f, 0.95f);

            RectTransform rtPanel = panelObj.GetComponent<RectTransform>();
            rtPanel.sizeDelta = new Vector2(1400f, 840f);

            // Textos del resumen (ajustados ligeramente hacia arriba para dar espacio al botón)
            CrearTexto(panelObj.transform, "¡Mochila recuperada!", 54, new Vector2(0f, 300f));
            CrearTexto(panelObj.transform, "Leo encontró lo que había perdido.", 34, new Vector2(0f, 190f));

            string resumen = $"Residuos recogidos: {recogidos} de {total} ({porcentaje} %)\nAnimales afectados: {animales}";
            CrearTexto(panelObj.transform, resumen, 36, new Vector2(0f, 60f));

            CrearTexto(panelObj.transform, "Gracias por acompañar a Leo y ayudar a cuidar el bosque.", 30, new Vector2(0f, -100f));

            // Crear el botón de reiniciar partida
            CrearBotonReiniciar(panelObj.transform, "Iniciar nuevamente", new Vector2(0f, -240f));

            // Pausar el juego y liberar el cursor del ratón
            Time.timeScale = 0f;
            Cursor.visible = true;
            Cursor.lockState = CursorLockMode.None;
        }

        private void CrearBotonReiniciar(Transform parent, string textoBoton, Vector2 posicion)
        {
            GameObject btnObj = new GameObject("BotonReiniciar", typeof(RectTransform));
            btnObj.transform.SetParent(parent, false);

            Image btnImage = btnObj.AddComponent<Image>();
            btnImage.color = new Color(0.18f, 0.65f, 0.32f, 1f); // Verde bosque

            Button btn = btnObj.AddComponent<Button>();
            btn.targetGraphic = btnImage;

            // Efecto de color al pasar el ratón por encima
            ColorBlock colores = btn.colors;
            colores.normalColor = new Color(0.18f, 0.65f, 0.32f, 1f);
            colores.highlightedColor = new Color(0.24f, 0.78f, 0.40f, 1f);
            colores.pressedColor = new Color(0.12f, 0.48f, 0.22f, 1f);
            btn.colors = colores;

            btn.onClick.AddListener(ReiniciarPartida);

            RectTransform rtBtn = btnObj.GetComponent<RectTransform>();
            rtBtn.sizeDelta = new Vector2(440f, 80f);
            rtBtn.anchoredPosition = posicion;

            // Texto dentro del botón
            GameObject txtObj = new GameObject("TextoBoton", typeof(RectTransform));
            txtObj.transform.SetParent(btnObj.transform, false);

            Text txt = txtObj.AddComponent<Text>();
            txt.text = textoBoton;
            txt.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            txt.fontSize = 32;
            txt.fontStyle = FontStyle.Bold;
            txt.alignment = TextAnchor.MiddleCenter;
            txt.color = Color.white;

            Shadow sombra = txtObj.AddComponent<Shadow>();
            sombra.effectColor = Color.black;
            sombra.effectDistance = new Vector2(2f, -2f);

            RectTransform rtTxt = txtObj.GetComponent<RectTransform>();
            rtTxt.anchorMin = Vector2.zero;
            rtTxt.anchorMax = Vector2.one;
            rtTxt.offsetMin = Vector2.zero;
            rtTxt.offsetMax = Vector2.zero;
        }

        public void ReiniciarPartida()
        {
            // 1. Reanudar el tiempo del juego
            Time.timeScale = 1f;

            // 2. Reiniciar el contador de residuos y animales a 0
            ForestCareProgress.ReiniciarProgreso();

            // 3. Cargar la escena inicial (Start o Zone1)
            if (!string.IsNullOrEmpty(escenaInicial) && Application.CanStreamedLevelBeLoaded(escenaInicial))
            {
                SceneManager.LoadScene(escenaInicial);
            }
            else
            {
                SceneManager.LoadScene(0);
            }
        }

        private static void CrearTexto(Transform parent, string contenido, int tamano, Vector2 posicion)
        {
            GameObject txtObj = new GameObject("TextoUI", typeof(RectTransform));
            txtObj.transform.SetParent(parent, false);

            Text txt = txtObj.AddComponent<Text>();
            txt.text = contenido;
            txt.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            txt.fontSize = tamano;
            txt.fontStyle = FontStyle.Bold;
            txt.alignment = TextAnchor.MiddleCenter;
            txt.color = Color.white;

            Shadow sombra = txtObj.AddComponent<Shadow>();
            sombra.effectColor = Color.black;
            sombra.effectDistance = new Vector2(2f, -2f);

            RectTransform rt = txtObj.GetComponent<RectTransform>();
            rt.sizeDelta = new Vector2(1200f, 160f);
            rt.anchoredPosition = posicion;
        }
    }
}
