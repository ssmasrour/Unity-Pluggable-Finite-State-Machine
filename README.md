# Unity Pluggable Finite State Machine

This is a small, pluggable finite state machine for Unity AI. It uses ScriptableObjects for states, actions, decisions, and transitions, so behavior can be mixed and reused without turning one controller script into a giant switch statement.

The idea is simple: code the small pieces once, then build NPC behavior in the Inspector. A programmer can make a new action or decision, and a designer can wire it into a state without touching the controller.

## What You Get

- ScriptableObject states that can share reusable actions.
- Transitions driven by decisions, with true and false target states.
- A normal state lifecycle: enter, update, fixed update, late update, and exit.
- Helper methods for common NavMeshAgent work, like stopping, resuming, setting destinations, and picking waypoints.
- Animator parameter support for simple state-based animation changes.
- Compatibility with the original demo assets.

## Core Concepts

### State

A state is just a list of things to do, plus a list of possible ways to leave that state. Each frame, the controller checks the current state's transitions once. The first transition that points to a valid next state wins, then the active state's actions run.

If a transition result should keep the NPC in the same state, leave that target empty.

### Action

Actions are the actual work a state performs. They are ScriptableObjects too, so the same action can be reused in different states. Override only the hooks you need.

```csharp
using UnityEngine;

namespace Sahab.AI
{
    [CreateAssetMenu(menuName = "AI/Action/Patrol")]
    public class PatrolAction : IAction
    {
        public override void Entry(StateController fsm)
        {
            fsm.ResumeNavigation();
        }

        public override void OnUpdate(StateController fsm)
        {
            if (!fsm.HasReachedDestination()) return;
            if (!fsm.TryGetRandomWayPoint(out Transform waypoint)) return;

            fsm.SetDestination(waypoint.position);
        }

        public override void Exit(StateController fsm)
        {
            fsm.StopNavigation();
        }
    }
}
```

### Decision

Decisions answer one question: should this transition take the true path or the false path?

```csharp
using UnityEngine;

namespace Sahab.AI
{
    [CreateAssetMenu(menuName = "AI/Decision/State Timer")]
    public class StateTimerDecision : IDecision
    {
        [SerializeField] private float seconds = 3f;

        public override bool Check(StateController fsm)
        {
            return fsm.StateElapsedTime >= seconds;
        }
    }
}
```

The built-in health threshold decision looks for a MonoBehaviour on the same GameObject that implements `IHealthProvider`.

## Setup

1. Add `StateController` to the NPC root.
2. Assign or let it auto-detect a `NavMeshAgent` and child `Animator`.
3. Assign a start state.
4. Add waypoint transforms if using wandering behavior.
5. Create state assets from `Assets/Create/AI/State`.
6. Create action and decision assets from `Assets/Create/AI/...`.
7. Add transitions in priority order. Put the most important checks first, because the first valid target is the one that gets used.

## Demo Behavior

The demo starts in Idle, moves into Wandering after the timer decision passes, switches to Chase when the player is visible, and goes back to Wandering when the player is lost. The included animator uses the `Move` float parameter for movement blending.
