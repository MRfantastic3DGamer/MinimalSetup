using AgentActions.SystemGroups;
using AI.AIRuntimeDataModels;
using Player;
using Unity.Collections;
using Unity.Entities;
using Unity.Mathematics;
using Unity.Transforms;
using UnityEngine;

namespace AI.LOD
{
    /// <summary>
    /// Runs early each frame to:
    /// 1. Attach <see cref="AgentLOD"/> + <see cref="AgentSimplifiedMovement"/> to newly-spawned AI entities.
    /// 2. Compute camera distance and assign LOD tiers.
    /// 3. Enable / disable <see cref="AgentSimplifiedMovement"/> so physics systems skip far agents.
    /// 4. Cache the ground-Y when an agent transitions into simplified movement.
    /// </summary>
    [UpdateInGroup(typeof(PreFixedStepSimulationSystemGroup), OrderFirst = true)]
    public partial class AgentLODSystem : SystemBase
    {
        EntityQuery _uninitializedQuery;

        protected override void OnCreate()
        {
            _uninitializedQuery = GetEntityQuery(
                ComponentType.ReadOnly<CurrentActuatorState>(),
                ComponentType.ReadOnly<LocalTransform>(),
                ComponentType.Exclude<AgentLOD>(),
                ComponentType.Exclude<PlayerCharacterTag>());
        }

        protected override void OnUpdate()
        {
            if (!SystemAPI.HasSingleton<AgentLODSingleton>())
            {
                var singletonEntity = EntityManager.CreateEntity();
                EntityManager.AddComponentData(singletonEntity, AgentLODSingleton.Default);
            }

            var configEntity = SystemAPI.GetSingletonEntity<AgentLODSingleton>();
            var config = SystemAPI.GetSingleton<AgentLODSingleton>();
            config.FrameCount = World.SequenceNumber;
            EntityManager.SetComponentData(configEntity, config);

            InitializeNewAgents(ref config);
            UpdateLOD(ref config);
        }

        void InitializeNewAgents(ref AgentLODSingleton config)
        {
            if (_uninitializedQuery.IsEmpty) return;

            var entities = _uninitializedQuery.ToEntityArray(Allocator.Temp);
            for (int i = 0; i < entities.Length; i++)
            {
                var entity = entities[i];
                EntityManager.AddComponentData(entity, new AgentLOD
                {
                    DistanceSqToCamera = 0f,
                    Tier = 0,
                    BrainUpdateInterval = config.NearBrainInterval,
                    GroundY = EntityManager.GetComponentData<LocalTransform>(entity).Position.y,
                });
                EntityManager.AddComponent<AgentSimplifiedMovement>(entity);
                EntityManager.SetComponentEnabled<AgentSimplifiedMovement>(entity, false);
            }
            entities.Dispose();
        }

        void UpdateLOD(ref AgentLODSingleton config)
        {
            float3 cameraPos = GetCameraPosition();

            foreach (var (lod, transform, simplifiedMovement, entity) in
                     SystemAPI.Query<RefRW<AgentLOD>, RefRO<LocalTransform>, EnabledRefRW<AgentSimplifiedMovement>>()
                         .WithPresent<AgentSimplifiedMovement>()
                         .WithEntityAccess())
            {
                float distSq = math.distancesq(cameraPos, transform.ValueRO.Position);
                ref var l = ref lod.ValueRW;
                byte prevTier = l.Tier;
                l.DistanceSqToCamera = distSq;

                if (distSq < config.NearDistanceSq)
                {
                    l.Tier = 0;
                    l.BrainUpdateInterval = config.NearBrainInterval;
                }
                else if (distSq < config.FarDistanceSq)
                {
                    l.Tier = 1;
                    l.BrainUpdateInterval = config.MidBrainInterval;
                }
                else
                {
                    l.Tier = 2;
                    l.BrainUpdateInterval = config.FarBrainInterval;
                }

                bool wantSimplified = l.Tier >= 2;
                bool wasSimplified = simplifiedMovement.ValueRO;

                if (wantSimplified && !wasSimplified)
                {
                    l.GroundY = transform.ValueRO.Position.y;
                }

                simplifiedMovement.ValueRW = wantSimplified;
            }
        }

        static float3 GetCameraPosition()
        {
            var cam = Camera.main;
            if (cam != null) return cam.transform.position;
            return float3.zero;
        }
    }
}
