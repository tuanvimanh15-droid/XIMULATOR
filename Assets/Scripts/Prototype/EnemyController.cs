using UnityEngine;

namespace XIMULATOR.Prototype
{
    /// <summary>
    /// Simple enemy patrol/chase controller for the playable sample.
    /// </summary>
    public class EnemyController : MonoBehaviour
    {
        [SerializeField] private float moveSpeed = 3f;
        [SerializeField] private float patrolRadius = 4f;
        [SerializeField] private float chaseDistance = 6f;
        [SerializeField] private float catchDistance = 1.25f;

        private Vector3 origin;
        private Vector3 patrolTarget;
        private Transform player;

        private void Start()
        {
            origin = transform.position;
            ChooseNewPatrolTarget();
        }

        private void Update()
        {
            if (PrototypeGameManager.Instance == null || PrototypeGameManager.Instance.CurrentState != PrototypeGameState.Playing)
            {
                return;
            }

            if (player == null && PrototypeGameManager.Instance.PlayerTransform != null)
            {
                player = PrototypeGameManager.Instance.PlayerTransform;
            }

            Vector3 target = patrolTarget;
            if (player != null)
            {
                float distanceToPlayer = Vector3.Distance(transform.position, player.position);
                if (distanceToPlayer <= catchDistance)
                {
                    PrototypeGameManager.Instance.TriggerGameOver("The roaming drone caught you.");
                    return;
                }

                if (distanceToPlayer <= chaseDistance)
                {
                    target = player.position;
                }
            }

            MoveTowards(target);

            if (target == patrolTarget && Vector3.Distance(transform.position, patrolTarget) < 0.3f)
            {
                ChooseNewPatrolTarget();
            }
        }

        private void MoveTowards(Vector3 target)
        {
            Vector3 direction = target - transform.position;
            direction.y = 0f;

            if (direction.sqrMagnitude < 0.01f)
            {
                return;
            }

            Vector3 step = direction.normalized * moveSpeed * Time.deltaTime;
            transform.position += step;
            transform.forward = direction.normalized;
        }

        private void ChooseNewPatrolTarget()
        {
            Vector2 randomOffset = Random.insideUnitCircle * patrolRadius;
            patrolTarget = origin + new Vector3(randomOffset.x, 0f, randomOffset.y);
        }
    }
}
