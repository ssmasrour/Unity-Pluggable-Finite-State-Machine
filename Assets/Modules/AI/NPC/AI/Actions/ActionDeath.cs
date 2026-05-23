using UnityEngine;

namespace Sahab.AI
{
    [CreateAssetMenu(menuName = "AI/Action/Death")]
    public class ActionDeath : IAction
    {
        [Min(0f)]
        [SerializeField] private float destroyDelay;

        public override void Entry(StateController fsm)
        {
            fsm.StopNavigation();
            Destroy(fsm.gameObject, destroyDelay);
        }
    }
}
