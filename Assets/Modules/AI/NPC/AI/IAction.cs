using UnityEngine;

namespace Sahab.AI
{
    /// <summary>
    /// ScriptableObject command that can plug into a state.
    /// Override only the lifecycle methods your action needs.
    /// </summary>
    public abstract class IAction : ScriptableObject
    {
        public virtual void Entry(StateController fsm) { }

        public virtual void OnUpdate(StateController fsm) { }

        public virtual void OnFixedUpdate(StateController fsm) { }

        public virtual void OnLateUpdate(StateController fsm) { }

        public virtual void Exit(StateController fsm) { }
    }
}
