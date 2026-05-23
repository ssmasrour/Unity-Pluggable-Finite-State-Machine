using UnityEngine;

namespace Sahab.AI
{
    [CreateAssetMenu(menuName = "AI/Action/Wandering")]
    public class ActionWandering : IAction
    {
        [Min(0f)]
        [SerializeField] private float arrivalTolerance = 0.1f;

        public override void Entry(StateController fsm)
        {
            fsm.ResumeNavigation();
            MoveToNextWaypoint(fsm, true);
        }

        public override void OnUpdate(StateController fsm)
        {
            if (fsm.HasReachedDestination(arrivalTolerance))
            {
                MoveToNextWaypoint(fsm, false);
            }
        }

        private void MoveToNextWaypoint(StateController fsm, bool logMissingWaypoints)
        {
            if (fsm.TryGetRandomWayPoint(out Transform waypoint))
            {
                fsm.SetDestination(waypoint.position);
                return;
            }

            if (logMissingWaypoints)
            {
                Debug.LogWarning($"'{name}' could not find a valid waypoint for '{fsm.name}'.", fsm);
            }
        }
    }
}
