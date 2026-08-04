using UnityEngine;
using System;

namespace XIMULATOR.Core
{
    /// <summary>
    /// Manages game time and day/night cycle
    /// </summary>
    public class TimeManager : MonoBehaviour
    {
        [Header("Time Settings")]
        [SerializeField] private float gameMinutesPerRealSecond = 1f;
        [SerializeField] private float sunRotationSpeed = 0.25f;

        [Header("References")]
        [SerializeField] private Light sunLight;

        private float currentGameTime = 0f;
        private int currentDay = 0;

        public event Action<int, int> OnTimeChanged;
        public event Action<int> OnDayChanged;

        private void Start()
        {
            currentGameTime = 360f;
            if (sunLight == null)
            {
                sunLight = FindObjectOfType<Light>();
            }
        }

        private void Update()
        {
            if (GameManager.Instance.IsPaused)
                return;

            currentGameTime += Time.deltaTime * gameMinutesPerRealSecond;

            if (currentGameTime >= 1440f)
            {
                currentGameTime -= 1440f;
                currentDay++;
                OnDayChanged?.Invoke(currentDay);
                Debug.Log($"📅 Day {currentDay} started");
            }

            UpdateSunRotation();

            int hour = (int)(currentGameTime / 60f);
            int minute = (int)(currentGameTime % 60f);
            OnTimeChanged?.Invoke(hour, minute);
        }

        private void UpdateSunRotation()
        {
            if (sunLight == null)
                return;

            float sunAngle = (currentGameTime / 1440f) * 360f - 90f;
            sunLight.transform.rotation = Quaternion.Euler(sunAngle, 0f, 0f);

            float normalizedTime = currentGameTime / 1440f;
            float intensity = Mathf.Sin(normalizedTime * Mathf.PI) * 1.5f;
            sunLight.intensity = Mathf.Clamp01(intensity);
        }

        public (int hour, int minute) GetCurrentTime()
        {
            int hour = (int)(currentGameTime / 60f);
            int minute = (int)(currentGameTime % 60f);
            return (hour, minute);
        }

        public int GetCurrentDay() => currentDay;
        public float GetGameTimeInMinutes() => currentGameTime;

        public string GetTimeString()
        {
            int hour = (int)(currentGameTime / 60f);
            int minute = (int)(currentGameTime % 60f);
            return $"{hour:D2}:{minute:D2}";
        }

        public bool IsNight()
        {
            int hour = (int)(currentGameTime / 60f);
            return hour < 6 || hour >= 18;
        }
    }
}
