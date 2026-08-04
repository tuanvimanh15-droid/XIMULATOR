using UnityEngine;
using UnityEngine.SceneManagement;

namespace XIMULATOR.Prototype
{
    public enum PrototypeGameState
    {
        StartScreen,
        Playing,
        Paused,
        GameOver
    }

    /// <summary>
    /// Runtime bootstrapper that creates a complete playable sample scene.
    /// </summary>
    public class PrototypeGameManager : MonoBehaviour
    {
        public static PrototypeGameManager Instance { get; private set; }

        [SerializeField] private int totalObjectives = 3;
        [SerializeField] private float roundDurationSeconds = 90f;

        private PrototypeUIManager uiManager;
        private PrototypeAudioManager audioManager;
        private float timeRemaining;
        private int collectedObjectives;

        public PrototypeGameState CurrentState { get; private set; } = PrototypeGameState.StartScreen;
        public Transform PlayerTransform { get; private set; }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
        }

        private void Start()
        {
            Time.timeScale = 1f;
            EnsureSystems();
            BuildWorld();
            ResetRound();
        }

        private void Update()
        {
            if (InputManager.Instance == null)
            {
                return;
            }

            if (CurrentState == PrototypeGameState.StartScreen && InputManager.Instance.StartPressed)
            {
                StartRound();
                return;
            }

            if (CurrentState == PrototypeGameState.GameOver && InputManager.Instance.StartPressed)
            {
                SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
                return;
            }

            if (InputManager.Instance.PausePressed && (CurrentState == PrototypeGameState.Playing || CurrentState == PrototypeGameState.Paused))
            {
                TogglePause();
            }

            if (CurrentState != PrototypeGameState.Playing)
            {
                return;
            }

            timeRemaining -= Time.deltaTime;
            uiManager.UpdateHud(collectedObjectives, totalObjectives, timeRemaining);

            if (timeRemaining <= 0f)
            {
                TriggerGameOver("Time ran out.");
            }
        }

        public void CollectObjective(int value, string message)
        {
            if (CurrentState != PrototypeGameState.Playing)
            {
                return;
            }

            collectedObjectives += value;
            uiManager.ShowMessage(message);
            uiManager.UpdateHud(collectedObjectives, totalObjectives, timeRemaining);
            audioManager.PlayPickup();

            if (collectedObjectives >= totalObjectives)
            {
                TriggerGameOver("You secured the hospital supplies and won!");
            }
        }

        public void TriggerGameOver(string message)
        {
            if (CurrentState == PrototypeGameState.GameOver)
            {
                return;
            }

            CurrentState = PrototypeGameState.GameOver;
            Time.timeScale = 1f;
            uiManager.ShowPause(false);
            uiManager.ShowGameOver(message);
            audioManager.PlayGameOver();
        }

        private void EnsureSystems()
        {
            gameObject.AddComponent<InputManager>();
            uiManager = gameObject.AddComponent<PrototypeUIManager>();
            audioManager = gameObject.AddComponent<PrototypeAudioManager>();
            uiManager.BuildUI();
        }

        private void BuildWorld()
        {
            RenderSettings.ambientLight = new Color(0.65f, 0.68f, 0.72f);

            Camera.main.backgroundColor = new Color(0.47f, 0.68f, 0.89f);
            Camera.main.transform.position = new Vector3(0f, 14f, -12f);
            Camera.main.transform.rotation = Quaternion.Euler(45f, 0f, 0f);

            Light light = new GameObject("Directional Light").AddComponent<Light>();
            light.type = LightType.Directional;
            light.intensity = 1.1f;
            light.transform.rotation = Quaternion.Euler(50f, -30f, 0f);

            GameObject ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
            ground.name = "Ground";
            ground.transform.localScale = new Vector3(2f, 1f, 2f);
            ground.GetComponent<Renderer>().material.color = new Color(0.25f, 0.45f, 0.25f);

            CreateHospital();
            CreatePlayer();
            CreateEnemy();
            CreateObjective(new Vector3(-5f, 0.75f, 4f), Color.yellow, "Medical pack collected.");
            CreateObjective(new Vector3(0f, 0.75f, 8f), Color.cyan, "Power cell restored.");
            CreateObjective(new Vector3(6f, 0.75f, 2f), Color.magenta, "Patient records secured.");
        }

        private void CreateHospital()
        {
            GameObject baseBlock = GameObject.CreatePrimitive(PrimitiveType.Cube);
            baseBlock.name = "Hospital";
            baseBlock.transform.position = new Vector3(0f, 1.5f, 8f);
            baseBlock.transform.localScale = new Vector3(8f, 3f, 5f);
            baseBlock.GetComponent<Renderer>().material.color = Color.white;

            GameObject sign = GameObject.CreatePrimitive(PrimitiveType.Cube);
            sign.name = "HospitalSign";
            sign.transform.position = new Vector3(0f, 3.5f, 5.35f);
            sign.transform.localScale = new Vector3(2f, 0.5f, 0.2f);
            sign.GetComponent<Renderer>().material.color = Color.red;
        }

        private void CreatePlayer()
        {
            GameObject player = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            player.name = "Player";
            player.transform.position = new Vector3(0f, 1f, -6f);
            player.AddComponent<CharacterController>();
            player.AddComponent<PlayerController>();
            player.GetComponent<Renderer>().material.color = new Color(0.15f, 0.45f, 0.95f);
            PlayerTransform = player.transform;
        }

        private void CreateEnemy()
        {
            GameObject enemy = GameObject.CreatePrimitive(PrimitiveType.Cube);
            enemy.name = "EnemyDrone";
            enemy.transform.position = new Vector3(4f, 0.75f, 0f);
            enemy.transform.localScale = new Vector3(1.5f, 1.5f, 1.5f);
            enemy.GetComponent<Renderer>().material.color = new Color(0.8f, 0.2f, 0.2f);
            enemy.AddComponent<EnemyController>();
        }

        private void CreateObjective(Vector3 position, Color color, string message)
        {
            GameObject objective = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            objective.name = "Objective";
            objective.transform.position = position;
            objective.transform.localScale = Vector3.one * 1.2f;
            objective.GetComponent<Renderer>().material.color = color;
            objective.AddComponent<PrototypeInteractable>().Configure(message, 1);
        }

        private void ResetRound()
        {
            timeRemaining = roundDurationSeconds;
            collectedObjectives = 0;
            CurrentState = PrototypeGameState.StartScreen;
            uiManager.ShowStart(true);
            uiManager.ShowPause(false);
            uiManager.HideGameOver();
            uiManager.ShowMessage("Reach the hospital grounds and recover all three supplies.");
            uiManager.UpdateHud(collectedObjectives, totalObjectives, timeRemaining);
        }

        private void StartRound()
        {
            CurrentState = PrototypeGameState.Playing;
            uiManager.ShowStart(false);
            uiManager.ShowMessage("Mission started.");
            audioManager.PlayStart();
        }

        private void TogglePause()
        {
            if (CurrentState == PrototypeGameState.Playing)
            {
                CurrentState = PrototypeGameState.Paused;
                Time.timeScale = 0f;
                uiManager.ShowPause(true);
            }
            else if (CurrentState == PrototypeGameState.Paused)
            {
                CurrentState = PrototypeGameState.Playing;
                Time.timeScale = 1f;
                uiManager.ShowPause(false);
            }
        }
    }
}
