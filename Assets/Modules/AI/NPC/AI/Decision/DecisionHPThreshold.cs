using UnityEngine;

namespace Sahab.AI
{
    [CreateAssetMenu(menuName = "AI/Decision/Health Point Threshold")]
    public class DecisionHPThreshold : IDecision
    {
        [Tooltip("Decision passes when the attached health provider is at or below this value.")]
        [SerializeField] private float threshold;

        public override bool Check(StateController fsm)
        {
            if (fsm == null || !TryGetHealth(fsm, out float currentHealth))
            {
                return false;
            }

            return currentHealth <= Mathf.Abs(threshold);
        }

        private static bool TryGetHealth(StateController fsm, out float currentHealth)
        {
            currentHealth = 0f;
            MonoBehaviour[] behaviours = fsm.GetComponents<MonoBehaviour>();

            for (int i = 0; i < behaviours.Length; i++)
            {
                if (behaviours[i] is IHealthProvider healthProvider)
                {
                    currentHealth = healthProvider.CurrentHealth;
                    return true;
                }
            }

            return false;
        }
    }

    public interface IHealthProvider
    {
        float CurrentHealth { get; }
    }
}
