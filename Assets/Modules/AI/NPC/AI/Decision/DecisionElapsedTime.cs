using UnityEngine;

namespace Sahab.AI
{
    [CreateAssetMenu(menuName = "AI/Decision/Elapsed Time")]
    public class DecisionElapsedTime : IDecision
    {
        [Min(0f)]
        [SerializeField] private float time = 1f;

        public override bool Check(StateController fsm)
        {
            return fsm != null && fsm.StateElapsedTime >= time;
        }
    }
}
