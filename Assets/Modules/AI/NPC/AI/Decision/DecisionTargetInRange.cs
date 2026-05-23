using UnityEngine;

namespace Sahab.AI
{
    [CreateAssetMenu(menuName = "AI/Decision/TargetInRange")]
    public class DecisionTargetInRange : IDecision
    {
        [Min(0f)]
        [SerializeField] private float checkingRange = 10f;

        [Range(0f, 360f)]
        [SerializeField] private float viewAngle = 90f;

        [Min(0f)]
        [SerializeField] private float eyeHeight = 1.5f;

        [SerializeField] private LayerMask obstacleMask;

        public override bool Check(StateController fsm)
        {
            return fsm != null && fsm.Player != null && CanSeeTarget(fsm.transform, fsm.Player);
        }

        private bool CanSeeTarget(Transform origin, Transform target)
        {
            Vector3 originPosition = origin.position + Vector3.up * eyeHeight;
            Vector3 targetPosition = target.position + Vector3.up * eyeHeight;
            Vector3 toTarget = targetPosition - originPosition;
            float distance = toTarget.magnitude;

            if (distance <= Mathf.Epsilon)
            {
                return true;
            }

            if (distance > checkingRange)
            {
                return false;
            }

            Vector3 direction = toTarget.normalized;
            float halfViewAngle = viewAngle * 0.5f;

            if (viewAngle < 360f && Vector3.Angle(origin.forward, direction) > halfViewAngle)
            {
                return false;
            }

            return obstacleMask.value == 0 ||
                   !Physics.Raycast(originPosition, direction, distance, obstacleMask, QueryTriggerInteraction.Ignore);
        }
    }
}
