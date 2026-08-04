using UnityEngine;
using UnityEngine.UI;

namespace XIMULATOR.Prototype
{
    /// <summary>
    /// Builds and updates the runtime UI for the prototype.
    /// </summary>
    public class PrototypeUIManager : MonoBehaviour
    {
        private Text hudText;
        private Text messageText;
        private GameObject startPanel;
        private GameObject pausePanel;
        private GameObject gameOverPanel;

        public void BuildUI()
        {
            Canvas canvas = new GameObject("PrototypeCanvas").AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.gameObject.AddComponent<CanvasScaler>().uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            canvas.gameObject.AddComponent<GraphicRaycaster>();

            BuildHud(canvas.transform);
            startPanel = CreatePanel(canvas.transform, "StartPanel", "XIMULATOR\nCollect all supplies and avoid the drone.\nWASD/Arrows to move, E to interact.\nPress Enter or Space to start.");
            pausePanel = CreatePanel(canvas.transform, "PausePanel", "Paused\nPress Esc to resume.");
            gameOverPanel = CreatePanel(canvas.transform, "GameOverPanel", "Game Over");

            pausePanel.SetActive(false);
            gameOverPanel.SetActive(false);
        }

        public void UpdateHud(int collected, int total, float timeRemaining)
        {
            if (hudText != null)
            {
                hudText.text = $"Supplies: {collected}/{total}\nTime: {Mathf.CeilToInt(timeRemaining)}";
            }
        }

        public void ShowMessage(string message)
        {
            if (messageText != null)
            {
                messageText.text = message;
            }
        }

        public void ShowStart(bool visible) => startPanel.SetActive(visible);
        public void ShowPause(bool visible) => pausePanel.SetActive(visible);

        public void ShowGameOver(string message)
        {
            gameOverPanel.SetActive(true);
            gameOverPanel.GetComponentInChildren<Text>().text = message + "\nPress Enter or Space to restart.";
        }

        public void HideGameOver()
        {
            gameOverPanel.SetActive(false);
        }

        private void BuildHud(Transform parent)
        {
            GameObject hud = new GameObject("HUD");
            hud.transform.SetParent(parent, false);

            hudText = CreateText(hud.transform, "HUDText", new Vector2(10f, -10f), TextAnchor.UpperLeft, 24);
            RectTransform hudRect = hudText.rectTransform;
            hudRect.anchorMin = new Vector2(0f, 1f);
            hudRect.anchorMax = new Vector2(0f, 1f);
            hudRect.pivot = new Vector2(0f, 1f);
            hudRect.sizeDelta = new Vector2(400f, 120f);

            messageText = CreateText(hud.transform, "MessageText", new Vector2(0f, 30f), TextAnchor.LowerCenter, 22);
            RectTransform messageRect = messageText.rectTransform;
            messageRect.anchorMin = new Vector2(0.5f, 0f);
            messageRect.anchorMax = new Vector2(0.5f, 0f);
            messageRect.pivot = new Vector2(0.5f, 0f);
            messageRect.sizeDelta = new Vector2(700f, 80f);
        }

        private GameObject CreatePanel(Transform parent, string name, string text)
        {
            GameObject panel = new GameObject(name);
            panel.transform.SetParent(parent, false);
            Image image = panel.AddComponent<Image>();
            image.color = new Color(0f, 0f, 0f, 0.75f);

            RectTransform rect = panel.GetComponent<RectTransform>();
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;

            Text label = CreateText(panel.transform, name + "Text", Vector2.zero, TextAnchor.MiddleCenter, 30);
            label.text = text;
            label.rectTransform.anchorMin = new Vector2(0.5f, 0.5f);
            label.rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
            label.rectTransform.pivot = new Vector2(0.5f, 0.5f);
            label.rectTransform.sizeDelta = new Vector2(900f, 300f);

            return panel;
        }

        private Text CreateText(Transform parent, string name, Vector2 anchoredPosition, TextAnchor alignment, int fontSize)
        {
            GameObject textObject = new GameObject(name);
            textObject.transform.SetParent(parent, false);
            Text text = textObject.AddComponent<Text>();
            text.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
            text.fontSize = fontSize;
            text.alignment = alignment;
            text.color = Color.white;
            text.rectTransform.anchoredPosition = anchoredPosition;
            return text;
        }
    }
}
