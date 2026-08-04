using UnityEngine;

namespace XIMULATOR.Prototype
{
    /// <summary>
    /// Centralizes player input for movement and gameplay actions.
    /// </summary>
    public class InputManager : MonoBehaviour
    {
        public static InputManager Instance { get; private set; }

        public Vector2 MoveInput { get; private set; }
        public bool InteractPressed { get; private set; }
        public bool PausePressed { get; private set; }
        public bool StartPressed { get; private set; }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
        }

        private void Update()
        {
            MoveInput = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical")).normalized;
            InteractPressed = Input.GetKeyDown(KeyCode.E);
            PausePressed = Input.GetKeyDown(KeyCode.Escape);
            StartPressed = Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.Space);
        }

        private void LateUpdate()
        {
            InteractPressed = false;
            PausePressed = false;
            StartPressed = false;
        }
    }
}
