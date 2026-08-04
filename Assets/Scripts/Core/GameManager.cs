using UnityEngine;
using System.Collections.Generic;

namespace XIMULATOR.Core
{
    /// <summary>
    /// Main game manager that handles overall game state and initialization
    /// </summary>
    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }

        [Header("Game Settings")]
        [SerializeField] private float gameSpeedMultiplier = 1f;
        [SerializeField] private bool isPaused = false;

        [Header("References")]
        public CityManager CityManager { get; private set; }
        public ResourceManager ResourceManager { get; private set; }
        public TimeManager TimeManager { get; private set; }
        public NPCManager NPCManager { get; private set; }
        public HospitalManager HospitalManager { get; private set; }
        public UIManager UIManager { get; private set; }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);

            InitializeManagers();
        }

        private void InitializeManagers()
        {
            CityManager = GetComponent<CityManager>() ?? gameObject.AddComponent<CityManager>();
            ResourceManager = GetComponent<ResourceManager>() ?? gameObject.AddComponent<ResourceManager>();
            TimeManager = GetComponent<TimeManager>() ?? gameObject.AddComponent<TimeManager>();
            NPCManager = GetComponent<NPCManager>() ?? gameObject.AddComponent<NPCManager>();
            HospitalManager = GetComponent<HospitalManager>() ?? gameObject.AddComponent<HospitalManager>();
            UIManager = GetComponent<UIManager>() ?? gameObject.AddComponent<UIManager>();

            Debug.Log("✅ All Game Managers Initialized");
        }

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                TogglePause();
            }

            if (!isPaused)
            {
                Time.timeScale = gameSpeedMultiplier;
            }
            else
            {
                Time.timeScale = 0f;
            }
        }

        public void TogglePause()
        {
            isPaused = !isPaused;
            Debug.Log(isPaused ? "⏸️ Game Paused" : "▶️ Game Resumed");
        }

        public void SetGameSpeed(float speed)
        {
            gameSpeedMultiplier = Mathf.Clamp(speed, 0.1f, 5f);
            Debug.Log($"⚡ Game Speed: {gameSpeedMultiplier}x");
        }

        public bool IsPaused => isPaused;
    }
}
