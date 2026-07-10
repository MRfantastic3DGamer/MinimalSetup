# Modular Character Controller System (DOTS)

A production-ready, modular character controller system for Unity DOTS, using a Finite State Machine (FSM) architecture.

## Overview

The system is designed for maximum modularity. Each state is self-contained with its own:
- **Config Component**: Tunable parameters (Speed, Jump Force, etc.).
- **Variables Component**: Runtime state data.
- **Logic Functions**: Static methods for Enter, Exit, Update, and Transitions.

## Architecture

### Core Components
- `AvailableStatesComponent`: Bitmask/Bools enabling specific states for an entity.
- `CurrentStateComponent`: Tracks current/previous state and duration.
- `CharacterGrounding`: Shared ground detection results.

### Systems
1. **CharacterGroundingSystem**: Performs raycasts to detect ground.
2. **StateTransitionSystem**: Evaluates logic to switch states.
3. **StatePhysicsUpdateSystem**: Executes physics logic (movement, forces).
4. **StateVariableUpdateSystem**: Updates timers and counters.

## Adding a New State

To add a new state (e.g., `Dash`):

1.  **Add Enum**:
    Update `CharacterState` enum in `CoreComponents.cs`.

2.  **Create Components**:
    Create `DashStateConfig` (IComponentData) and `DashStateVariables` (IComponentData).

3.  **Implement Logic**:
    Create `DashStateFunctions` struct with:
    - `OnEnter`
    - `OnExit`
    - `OnPhysicsUpdate`
    - `OnVariableUpdate`
    - `EvaluateTransitions`

4.  **Update Systems**:
    - Add `ComponentLookup<DashStateConfig>` and `DashStateVariables` to:
        - `StateTransitionSystem`
        - `StatePhysicsUpdateSystem`
        - `StateVariableUpdateSystem`
    - Add `case CharacterState.Dash:` to the switch statements in each system.

5.  **Update Authoring**:
    - Add `EnableDash` bool and Config fields to `CharacterStateAuthoring`.
    - Update `Baker` to add the new components if enabled.

## Authoring

Use the `CharacterStateAuthoring` component on your character GameObject.
- Enable/Disable states using the checkboxes.
- Configure parameters for enabled states (using Odin Inspector foldouts).
- Ensure a `CharacterInput` component provider (e.g., Input System bridge) feeds data to the entity.

## Debugging

Add `CharacterStateDebugAuthoring` to visualize:
- Current State Name
- Velocity Vector
- Ground Check Ray
