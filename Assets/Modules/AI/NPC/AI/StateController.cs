using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Serialization;

namespace Sahab.AI
{
    public class StateController : MonoBehaviour
    {
        [Header("References")]
        [FormerlySerializedAs("NavAgent")]
        [SerializeField] private NavMeshAgent navAgent;

        [FormerlySerializedAs("Animator")]
        [SerializeField] private Animator animator;

        [SerializeField] private string playerTag = "Player";

        [Header("State Machine")]
        [SerializeField] private State _startState;

        [FormerlySerializedAs("wayPoints")]
        [SerializeField] private List<Transform> _wayPoints = new List<Transform>();

        [Header("Animation")]
        [SerializeField] private bool updateMoveParameter = true;
        [SerializeField] private string moveParameterName = "Move";
        [Min(0f)]
        [SerializeField] private float moveDampTime = 0.08f;

        private State _previousState;
        private State _currentState;
        private float _stateStartTime;
        private int _moveParameterHash;
        private bool _isInitialized;

        public Transform Player { get; private set; }

        public NavMeshAgent NavAgent
        {
            get => navAgent;
            set => navAgent = value;
        }

        public Animator Animator
        {
            get => animator;
            set => animator = value;
        }

        public State CurrentState => _currentState;

        public State PreviousState => _previousState;

        public IReadOnlyList<Transform> WayPoints => _wayPoints;

        public float StateElapsedTime => Time.time - _stateStartTime;

        [Obsolete("Use WayPoints instead.")]
        public List<Transform> wayPoints
        {
            get => _wayPoints;
            set => _wayPoints = value;
        }

        private void Awake()
        {
            CacheComponents();
            CacheAnimatorParameter();
        }

        private void Start()
        {
            _isInitialized = Initialize();
            enabled = _isInitialized;
        }

        private void Update()
        {
            if (!CanTick()) return;

            if (_currentState.TryGetTransition(this, out State nextState))
            {
                ChangeState(nextState);
            }

            _currentState?.OnUpdate(this);
            UpdateAnimatorMoveParameter();
        }

        private void FixedUpdate()
        {
            if (!CanTick()) return;

            _currentState.OnFixedUpdate(this);
        }

        private void LateUpdate()
        {
            if (!CanTick()) return;

            _currentState.OnLateUpdate(this);
        }

        private void OnValidate()
        {
            CacheComponents();
            CacheAnimatorParameter();
        }

        public bool ChangeState(State newState)
        {
            if (newState == null)
            {
                Debug.LogWarning($"{nameof(StateController)} on '{name}' ignored a null state change.", this);
                return false;
            }

            if (_currentState == newState)
            {
                return false;
            }

            _currentState?.Exit(this);
            _previousState = _currentState;
            _currentState = newState;
            _stateStartTime = Time.time;
            _currentState.Entry(this);

            return true;
        }

        public float StateTimer()
        {
            return StateElapsedTime;
        }

        public void SetPlayer(Transform player)
        {
            Player = player;
        }

        public void StopNavigation()
        {
            SetNavigationStopped(true);
        }

        public void ResumeNavigation()
        {
            SetNavigationStopped(false);
        }

        public void SetNavigationStopped(bool isStopped)
        {
            if (!TryGetReadyAgent(out NavMeshAgent agent)) return;

            agent.isStopped = isStopped;

            if (isStopped)
            {
                agent.ResetPath();
            }
        }

        public bool SetDestination(Vector3 destination)
        {
            if (!TryGetReadyAgent(out NavMeshAgent agent)) return false;

            if (agent.isStopped)
            {
                agent.isStopped = false;
            }

            return agent.SetDestination(destination);
        }

        public bool HasReachedDestination(float tolerance = 0f)
        {
            if (!TryGetReadyAgent(out NavMeshAgent agent)) return false;
            if (agent.pathPending) return false;
            if (!agent.hasPath) return true;

            float stoppingDistance = Mathf.Max(agent.stoppingDistance, tolerance);
            return agent.remainingDistance <= stoppingDistance;
        }

        public bool TryGetRandomWayPoint(out Transform waypoint)
        {
            waypoint = null;

            if (_wayPoints == null || _wayPoints.Count == 0)
            {
                return false;
            }

            int startIndex = UnityEngine.Random.Range(0, _wayPoints.Count);

            for (int i = 0; i < _wayPoints.Count; i++)
            {
                Transform candidate = _wayPoints[(startIndex + i) % _wayPoints.Count];

                if (candidate == null) continue;

                waypoint = candidate;
                return true;
            }

            return false;
        }

        public Transform GetRandomWayPoint()
        {
            return TryGetRandomWayPoint(out Transform waypoint) ? waypoint : null;
        }

        [Obsolete("Use StopNavigation, ResumeNavigation, or SetNavigationStopped instead.")]
        public void InactiveAgent(bool isStopped)
        {
            SetNavigationStopped(isStopped);
        }

        private bool Initialize()
        {
            ResolvePlayer();

            if (_startState == null)
            {
                Debug.LogError($"{nameof(StateController)} on '{name}' needs a start state.", this);
                return false;
            }

            if (navAgent == null)
            {
                Debug.LogWarning($"{nameof(StateController)} on '{name}' has no NavMeshAgent. Navigation actions will be ignored.", this);
            }

            if (animator == null)
            {
                Debug.LogWarning($"{nameof(StateController)} on '{name}' has no Animator. Animation actions will be ignored.", this);
            }

            ChangeState(_startState);
            return _currentState != null;
        }

        private bool CanTick()
        {
            return _isInitialized && _currentState != null;
        }

        private void CacheComponents()
        {
            if (navAgent == null)
            {
                navAgent = GetComponent<NavMeshAgent>();
            }

            if (animator == null)
            {
                animator = GetComponentInChildren<Animator>();
            }
        }

        private void CacheAnimatorParameter()
        {
            _moveParameterHash = string.IsNullOrWhiteSpace(moveParameterName)
                ? 0
                : UnityEngine.Animator.StringToHash(moveParameterName);
        }

        private void ResolvePlayer()
        {
            if (Player != null || string.IsNullOrWhiteSpace(playerTag)) return;

            try
            {
                GameObject player = GameObject.FindGameObjectWithTag(playerTag);
                Player = player != null ? player.transform : null;
            }
            catch (UnityException exception)
            {
                Debug.LogWarning($"Unable to resolve player with tag '{playerTag}': {exception.Message}", this);
            }
        }

        private bool TryGetReadyAgent(out NavMeshAgent agent)
        {
            agent = navAgent;
            return agent != null && agent.enabled && agent.isOnNavMesh;
        }

        private void UpdateAnimatorMoveParameter()
        {
            if (!updateMoveParameter || animator == null || navAgent == null || _moveParameterHash == 0) return;

            float speed = Mathf.Max(navAgent.speed, 0.01f);
            float normalizedSpeed = Mathf.Clamp01(navAgent.velocity.magnitude / speed);
            animator.SetFloat(_moveParameterHash, normalizedSpeed, moveDampTime, Time.deltaTime);
        }
    }
}
