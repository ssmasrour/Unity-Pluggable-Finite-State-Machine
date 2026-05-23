using UnityEngine;

namespace Sahab.AI
{
    [CreateAssetMenu(menuName = "AI/Action/Set Animator Parameter")]
    public class ActionPlayAnimation : IAction
    {
        [SerializeField] private string parameterName = "Move";
        [SerializeField] private AnimationType animationType = AnimationType.FloatType;
        [Space]
        [SerializeField] private bool boolValue;
        [SerializeField] private int intValue;
        [SerializeField] private float floatValue;

        public override void Entry(StateController fsm)
        {
            ApplyParameter(fsm);
        }

        private void ApplyParameter(StateController controller)
        {
            if (controller == null || controller.Animator == null || string.IsNullOrWhiteSpace(parameterName)) return;

            AnimatorControllerParameterType expectedType = GetExpectedParameterType(animationType);

            if (!HasParameter(controller.Animator, parameterName, expectedType))
            {
                Debug.LogWarning(
                    $"Animator on '{controller.name}' does not contain a {expectedType} parameter named '{parameterName}'.",
                    controller);
                return;
            }

            switch (animationType)
            {
                case AnimationType.BoolType:
                    controller.Animator.SetBool(parameterName, boolValue);
                    break;

                case AnimationType.IntType:
                    controller.Animator.SetInteger(parameterName, intValue);
                    break;

                case AnimationType.FloatType:
                    controller.Animator.SetFloat(parameterName, floatValue);
                    break;

                case AnimationType.TriggerType:
                    controller.Animator.SetTrigger(parameterName);
                    break;
            }
        }

        private static bool HasParameter(Animator animator, string parameter, AnimatorControllerParameterType expectedType)
        {
            AnimatorControllerParameter[] parameters = animator.parameters;

            for (int i = 0; i < parameters.Length; i++)
            {
                if (parameters[i].name == parameter && parameters[i].type == expectedType)
                {
                    return true;
                }
            }

            return false;
        }

        private static AnimatorControllerParameterType GetExpectedParameterType(AnimationType animationType)
        {
            switch (animationType)
            {
                case AnimationType.BoolType:
                    return AnimatorControllerParameterType.Bool;

                case AnimationType.IntType:
                    return AnimatorControllerParameterType.Int;

                case AnimationType.TriggerType:
                    return AnimatorControllerParameterType.Trigger;

                default:
                    return AnimatorControllerParameterType.Float;
            }
        }
    }

    public enum AnimationType
    {
        BoolType, IntType, FloatType, TriggerType
    }
}
