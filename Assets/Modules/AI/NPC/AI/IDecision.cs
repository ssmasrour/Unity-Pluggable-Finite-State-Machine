using UnityEngine;

namespace Sahab.AI
{
    /// <summary>
    /// ScriptableObject predicate used by transitions.
    /// </summary>
    public abstract class IDecision : ScriptableObject
    {
        public abstract bool Check(StateController fsm);
    }
}
