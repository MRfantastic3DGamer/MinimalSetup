using AgentActions.SystemGroups;
using AI.AIRuntimeDataModels;
using Unity.CharacterController;
using Unity.Entities;
using Unity.Mathematics;
using Unity.Transforms;
using UnityEditor;
using UnityEngine;

namespace Character.ModularStates.Systems
{
    [UpdateInGroup(typeof(CharacterUIPresentationSystemGroup))]
    public partial class CharacterStateDebugSystem : SystemBase
    {
        protected override void OnUpdate()
        {
#if UNITY_EDITOR
            foreach (var (state, body, debug, transform, entity) in 
                     SystemAPI.Query<RefRO<CurrentStateComponent>, RefRO<KinematicCharacterBody>, RefRO<CharacterStateDebug>, RefRO<LocalTransform>>()
                         .WithEntityAccess())
            {
                var pos = transform.ValueRO.Position;

                if (debug.ValueRO.ShowStateLabel)
                {
                    string label = $"{state.ValueRO.CurrentState}\n(Prev: {state.ValueRO.PreviousState})\nTime: {state.ValueRO.TimeInState:F2}s";
                    Handles.Label((Vector3)(pos + new float3(0, 2f, 0)), label);
                }

                if (debug.ValueRO.ShowVelocity)
                {
                    Debug.DrawRay(pos, body.ValueRO.RelativeVelocity, Color.green);
                }

                if (debug.ValueRO.ShowGroundCheck)
                {
                    Color groundColor = body.ValueRO.IsGrounded ? Color.green : Color.red;
        
                    // Draw ground normal
                    if (body.ValueRO.IsGrounded)
                        Debug.DrawRay(pos, body.ValueRO.GroundHit.Normal, groundColor);
                    else
                        Debug.DrawRay(pos, new float3(0, -1, 0), groundColor);
                }
            }
#endif
        }
    }
}