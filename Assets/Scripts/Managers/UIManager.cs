using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace XIMULATOR.Core
{
    /// <summary>
    /// Manages all UI elements and displays
    /// </summary>
    public class UIManager : MonoBehaviour
    {
        [Header("UI Text Elements")]
        [SerializeField] private TextMeshProUGUI resourcesText;
        [SerializeField] private TextMeshProUGUI timeText;
        [SerializeField] private TextMeshProUGUI npcText;
        [SerializeField] private TextMeshProUGUI hospitalText;

        private void Start()
        {
            InitializeUI();
            SubscribeToEvents();
        }

        private void InitializeUI()
        {
            Debug.Log("✅ UI Manager initialized");
        }

        private void SubscribeToEvents()
        {
            if (GameManager.Instance.ResourceManager != null)
            {
                GameManager.Instance.ResourceManager.OnResourcesChanged += UpdateResourcesDisplay;
            }

            if (GameManager.Instance.TimeManager != null)
            {
                GameManager.Instance.TimeManager.OnTimeChanged += UpdateTimeDisplay;
            }
        }

        private void UpdateResourcesDisplay(Resources resources)
        {
            if (resourcesText != null)
            {
                resourcesText.text = resources.ToString();
            }
        }

        private void UpdateTimeDisplay(int hour, int minute)
        {
            if (timeText != null)
            {
                timeText.text = $"🕐 {hour:D2}:{minute:D2}";
            }
        }
    }
}
