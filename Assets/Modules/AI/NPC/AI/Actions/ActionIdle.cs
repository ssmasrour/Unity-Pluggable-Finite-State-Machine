using UnityEngine;

namespace Sahab.AI
{
    [CreateAssetMenu(menuName = "AI/Action/Idle")]
    public class ActionIdle : IAction
    {
        public override void Entry(StateController fsm)
        {
            fsm.StopNavigation();
        }
    }
}
