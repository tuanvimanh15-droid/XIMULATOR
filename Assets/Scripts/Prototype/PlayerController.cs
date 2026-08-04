using UnityEngine;

namespace XIMULATOR.Prototype
{
    /// <summary>
    /// Controls player movement and interactions in the sample prototype.
    /// </summary>
    [RequireComponent(typeof(CharacterController))]
    public class PlayerController : MonoBehaviour
    {
        [SerializeField] private float moveSpeed = 6f;
        [SerializeField] private float gravity = -20f;
        [SerializeField] private float interactionRange = 3f;

        private CharacterController controller;
        private Vector3 velocity;

        private void Awake()
        {
            controller = GetComponent<CharacterController>();
        }

        private void Update()
        {
            if (PrototypeGameManager.Instance == null || PrototypeGameManager.Instance.CurrentState != PrototypeGameState.Playing)
            {
                return;
            }

            var input = InputManager.Instance != null ? InputManager.Instance.MoveInput : Vector2.zero;
            Vector3 move = new Vector3(input.x, 0f, input.y);
            controller.Move(move * moveSpeed * Time.deltaTime);

            if (move.sqrMagnitude > 0.001f)
            {
                transform.forward = move;
            }

            velocity.y += gravity * Time.deltaTime;
            controller.Move(velocity * Time.deltaTime);

            if (controller.isGrounded && velocity.y < 0f)
            {
                velocity.y = -2f;
            }

            if (InputManager.Instance != null && InputManager.Instance.InteractPressed)
            {
                TryInteract();
            }
        }

        private void TryInteract()
        {
            if (Physics.Raycast(transform.position + Vector3.up, transform.forward, out RaycastHit hit, interactionRange))
            {
                var interactable = hit.collider.GetComponent<PrototypeInteractable>();
                if (interactable != null)
                {
                    interactable.Interact();
                }
            }
        }
    }
}
