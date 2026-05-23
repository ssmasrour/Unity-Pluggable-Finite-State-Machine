using UnityEngine;

namespace Sahab.AI
{
    [CreateAssetMenu(menuName = "AI/Action/Chase")]
    public class ActionChase : IAction
    {
        public override void Entry(StateController fsm)
        {
            fsm.ResumeNavigation();
        }

        public override void OnUpdate(StateController fsm)
        {
            if (fsm.Player == null) return;

            fsm.SetDestination(fsm.Player.position);
        }

    }
}
