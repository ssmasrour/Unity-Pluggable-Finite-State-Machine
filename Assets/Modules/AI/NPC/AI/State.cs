using System;
using System.Collections.Generic;
using UnityEngine;

namespace Sahab.AI
{
    [CreateAssetMenu(menuName = "AI/State")]
    public class State : ScriptableObject
    {
        [SerializeField] private IAction[] actions = Array.Empty<IAction>();
        [SerializeField] private Transition[] transitions = Array.Empty<Transition>();

        public IReadOnlyList<IAction> Actions => actions ?? Array.Empty<IAction>();

        public IReadOnlyList<Transition> Transitions => transitions ?? Array.Empty<Transition>();


        public void Entry(StateController fsm)
        {
            if (actions == null) return;

            for (int i = 0; i < actions.Length; i++)
            {
                if (actions[i] == null) continue;

                actions[i].Entry(fsm);
            }
        }

        public void OnLateUpdate(StateController fsm)
        {
            if (actions == null) return;

            for (int i = 0; i < actions.Length; i++)
            {
                if (actions[i] == null) continue;

                actions[i].OnLateUpdate(fsm);
            }
        }

        public void OnUpdate(StateController fsm)
        {
            if (actions == null) return;

            for (int i = 0; i < actions.Length; i++)
            {
                if (actions[i] == null) continue;

                actions[i].OnUpdate(fsm);
            }
        }


        public void OnFixedUpdate(StateController fsm)
        {
            if (actions == null) return;

            for (int i = 0; i < actions.Length; i++)
            {
                if (actions[i] == null) continue;

                actions[i].OnFixedUpdate(fsm);
            }
        }

        public void Exit(StateController fsm)
        {
            if (actions == null) return;

            for (int i = actions.Length - 1; i >= 0; i--)
            {
                if (actions[i] == null) continue;

                actions[i].Exit(fsm);
            }
        }

        public bool TryGetTransition(StateController fsm, out State nextState)
        {
            nextState = null;

            if (transitions == null) return false;

            for (int i = 0; i < transitions.Length; i++)
            {
                if (transitions[i] == null) continue;

                if (transitions[i].TryGetNextState(fsm, this, out nextState))
                {
                    return true;
                }
            }

            return false;
        }

    }
}
