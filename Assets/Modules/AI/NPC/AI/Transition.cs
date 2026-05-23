using System;
using UnityEngine;
using UnityEngine.Serialization;

namespace Sahab.AI
{
    [System.Serializable]
    public class Transition
    {
        [SerializeField] private IDecision decision;

        [FormerlySerializedAs("TrueState")]
        [SerializeField] private State trueState;

        [FormerlySerializedAs("FalseState")]
        [SerializeField] private State falseState;

        [NonSerialized] private bool _loggedMissingDecision;

        public IDecision Decision => decision;

        public State TrueState => trueState;

        public State FalseState => falseState;

        public bool TryGetNextState(StateController fsm, State ownerState, out State nextState)
        {
            nextState = null;

            if (decision == null)
            {
                if (!_loggedMissingDecision)
                {
                    Debug.LogWarning($"State '{ownerState.name}' has a transition without a decision.", ownerState);
                    _loggedMissingDecision = true;
                }

                return false;
            }

            nextState = decision.Check(fsm) ? trueState : falseState;
            return nextState != null && nextState != ownerState;
        }
    }
}
