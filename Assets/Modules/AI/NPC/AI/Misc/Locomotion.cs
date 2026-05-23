using UnityEngine;
using UnityEngine.AI;

namespace Sahab.AI
{
    [RequireComponent(typeof(NavMeshAgent))]
    public class Locomotion : MonoBehaviour
    {
        [SerializeField] private Animator animator;
        [SerializeField] private string speedParameterName = "Move";
        [Min(0f)]
        [SerializeField] private float dampTime = 0.08f;

        private NavMeshAgent _agent;
        private int _speedParameterHash;

        private void Awake()
        {
            _agent = GetComponent<NavMeshAgent>();

            if (animator == null)
            {
                animator = GetComponentInChildren<Animator>();
            }

            _speedParameterHash = string.IsNullOrWhiteSpace(speedParameterName)
                ? 0
                : Animator.StringToHash(speedParameterName);
        }

        private void Update()
        {
            if (animator == null || _agent == null || _speedParameterHash == 0) return;

            float speed = Mathf.Max(_agent.speed, 0.01f);
            float normalizedSpeed = Mathf.Clamp01(_agent.velocity.magnitude / speed);
            animator.SetFloat(_speedParameterHash, normalizedSpeed, dampTime, Time.deltaTime);
        }
    }
}
