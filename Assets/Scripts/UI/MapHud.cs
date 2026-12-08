using UnityEngine;
using XMap.Core;

namespace XMap.UI
{
    public sealed class MapHud : MonoBehaviour
    {
        [SerializeField] private MapGameController game;
        private GUIStyle panel;
        private GUIStyle title;
        private GUIStyle button;
        private GUIStyle small;
        private Texture2D panelTexture;

        private void Awake()
        {
            if (game == null) game = FindObjectOfType<MapGameController>();
            panelTexture = new Texture2D(1, 1);
            panelTexture.SetPixel(0, 0, new Color(0.035f, 0.055f, 0.075f, 0.88f));
            panelTexture.Apply();
        }

        private void OnGUI()
        {
            if (game == null) return;
            EnsureStyles();
            float s = Mathf.Clamp(Screen.width / 430f, 0.78f, 1.35f);
            float margin = 12f * s;
            GUI.Box(new Rect(margin, margin, Screen.width - margin * 2, 58f * s), GUIContent.none, panel);
            GUI.Label(new Rect(margin + 14 * s, margin + 6 * s, 180 * s, 24 * s), "xMap", title);
            GUI.Label(new Rect(margin + 14 * s, margin + 31 * s, Screen.width - 180 * s, 20 * s),
                game.Status, small);
            GUI.Label(new Rect(Screen.width - 120 * s, margin + 17 * s, 105 * s, 24 * s),
                "РЕЖИМ  " + (game.EditorMode ? "EDIT" : "PLAY"), small);

            float bottom = Screen.height - 70f * s;
            float width = (Screen.width - margin * 2 - 12f * s) / 3f;
            DrawButton(new Rect(margin, bottom, width, 48f * s), "Захват", game.CaptureSelected);
            DrawButton(new Rect(margin + width + 6f * s, bottom, width, 48f * s), "Редактор", game.ToggleEditor);
            DrawButton(new Rect(margin + (width + 6f * s) * 2, bottom, width, 48f * s),
                game.ThreeDimensional ? "2D" : "3D", game.Toggle3D);

            float right = Screen.width - 58f * s - margin;
            DrawButton(new Rect(right, Screen.height * 0.5f - 28f * s, 58f * s, 56f * s),
                "Сторона", game.CycleFaction);
            if (game.Selected != null)
            {
                GUI.Box(new Rect(margin, Screen.height * 0.5f - 28f * s, 145f * s, 56f * s), GUIContent.none, panel);
                GUI.Label(new Rect(margin + 10 * s, Screen.height * 0.5f - 18f * s, 130f * s, 40f * s),
                    game.Selected.Title, small);
            }
        }

        private void DrawButton(Rect rect, string text, System.Action action)
        {
            if (GUI.Button(rect, text, button)) action();
        }

        private void EnsureStyles()
        {
            if (panel != null) return;
            panel = new GUIStyle(GUI.skin.box) { normal = { background = panelTexture } };
            title = new GUIStyle(GUI.skin.label)
            {
                fontSize = Mathf.RoundToInt(19 * Mathf.Clamp(Screen.width / 430f, 0.8f, 1.3f)),
                fontStyle = FontStyle.Bold,
                normal = { textColor = new Color(0.9f, 0.95f, 1f) }
            };
            small = new GUIStyle(GUI.skin.label)
            {
                fontSize = Mathf.RoundToInt(11 * Mathf.Clamp(Screen.width / 430f, 0.8f, 1.3f)),
                normal = { textColor = new Color(0.67f, 0.76f, 0.84f) }
            };
            button = new GUIStyle(GUI.skin.button)
            {
                fontSize = Mathf.RoundToInt(12 * Mathf.Clamp(Screen.width / 430f, 0.8f, 1.3f)),
                fontStyle = FontStyle.Bold,
                normal = { textColor = Color.white, background = panelTexture },
                active = { textColor = Color.cyan, background = panelTexture }
            };
        }

        private void OnDestroy()
        {
            if (panelTexture != null) Destroy(panelTexture);
        }
    }
}
