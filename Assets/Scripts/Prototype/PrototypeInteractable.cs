using UnityEngine;

namespace XIMULATOR.Prototype
{
    /// <summary>
    /// Collectible objective that advances the sample gameplay loop.
    /// </summary>
    public class PrototypeInteractable : MonoBehaviour
    {
        [SerializeField] private string pickupMessage = "Supplies secured.";
        [SerializeField] private int scoreValue = 1;

        public void Configure(string message, int score)
        {
            pickupMessage = message;
            scoreValue = score;
        }

        public void Interact()
        {
            if (PrototypeGameManager.Instance == null)
            {
                return;
            }

            PrototypeGameManager.Instance.CollectObjective(scoreValue, pickupMessage);
            Destroy(gameObject);
        }
    }
}
