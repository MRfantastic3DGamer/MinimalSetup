using AI.AIRuntimeDataModels;
using Character.Movement;
using Unity.Entities;
using Unity.Mathematics;
using Unity.Physics;
using Unity.CharacterController;

namespace Character.ModularStates
{
    public struct ModularCharacterUpdateContext
    {
        // Add any global lookups needed here, e.g., BouncySurface or other environment interactions
        public void OnSystemCreate(ref SystemState state)
        {
        }

        public void OnSystemUpdate(ref SystemState state)
        {
        }
    }

    // Main Processor that implements Unity.CharacterController.IKinematicCharacterProcessor
    public struct ModularCharacterProcessor : IKinematicCharacterProcessor<ModularCharacterUpdateContext>
    {
        public KinematicCharacterDataAccess CharacterDataAccess;
        public CharacterDataBlobReference CharacterDataReference;
        public RefRW<CurrentStateComponent> CurrentState;
        
        // We need access to state components. Since IKinematicCharacterProcessor is a struct and gets copied,
        // we can't easily inject dynamic lookups here for every state without passing them in context or having them in the struct.
        // However, the standard pattern in DOTS Character Controller is to have the System pass the necessary data or handle high-level logic.
        // But the Processor's PhysicsUpdate is called by the KinematicCharacterUpdateGroup.
        
        // To maintain the "Modular" nature inside this tight loop, we might need a different approach or 
        // put the State Logic *inside* the HandleVelocityControl or similar callback.
        
        // For this refactor, we will implement the REQUIRED KinematicCharacterUtilities lifecycle calls
        // and delegate the "Velocity Control" (movement logic) to our State Functions.
        
        // IMPORTANT: The processor needs access to the specific state components (Config/Variables) for the CURRENT state.
        // We can pass Lookups via the Context.
        
        // Let's assume we update the Context to hold all necessary Lookups.
        
        public void PhysicsUpdate(ref ModularCharacterUpdateContext context, ref KinematicCharacterUpdateContext baseContext)
        {
            ref CharacterMovementBlob movementBlob = ref CharacterDataReference.Blob.Value.Movement;
            ModularCharacterComponent characterComponent = GetModularCharacterConfig(in movementBlob);
            ref KinematicCharacterBody characterBody = ref CharacterDataAccess.CharacterBody.ValueRW;
            ref float3 characterPosition = ref CharacterDataAccess.LocalTransform.ValueRW.Position;

            // 1. Initialize
            KinematicCharacterUtilities.Update_Initialize(
                in this,
                ref context,
                ref baseContext,
                ref characterBody,
                CharacterDataAccess.CharacterHitsBuffer,
                CharacterDataAccess.DeferredImpulsesBuffer,
                CharacterDataAccess.VelocityProjectionHits,
                baseContext.Time.DeltaTime);

            // 2. Parent Movement
            KinematicCharacterUtilities.Update_ParentMovement(
                in this,
                ref context,
                ref baseContext,
                CharacterDataAccess.CharacterEntity,
                ref characterBody,
                CharacterDataAccess.CharacterProperties.ValueRO,
                CharacterDataAccess.PhysicsCollider.ValueRO,
                CharacterDataAccess.LocalTransform.ValueRO,
                ref characterPosition,
                characterBody.WasGroundedBeforeCharacterUpdate);

            // 3. Grounding Detection
            KinematicCharacterUtilities.Update_Grounding(
                in this,
                ref context,
                ref baseContext,
                ref characterBody,
                CharacterDataAccess.CharacterEntity,
                CharacterDataAccess.CharacterProperties.ValueRO,
                CharacterDataAccess.PhysicsCollider.ValueRO,
                CharacterDataAccess.LocalTransform.ValueRO,
                CharacterDataAccess.VelocityProjectionHits,
                CharacterDataAccess.CharacterHitsBuffer,
                ref characterPosition);

            // 4. Velocity Control (The "Brain" of the movement)
            // This is where our State Machine logic applies forces/velocity
            // We previously had this in StatePhysicsUpdateSystem.
            // In the "Processor" workflow, this is the callback time.
            // HOWEVER, we can't easily run our flexible StatePhysicsUpdateJob here because we are inside the CharacterController's loop.
            
            // OPTION A: Keep StatePhysicsUpdateSystem separate and running BEFORE the KinematicCharacterSystem.
            // Then, in this Processor, we just accept the velocity set by that system (or modify it slightly).
            // But KinematicCharacterSystem expects to drive the update loop.
            
            // OPTION B: Call the State Logic here.
            // This requires the Processor to have access to ALL state component lookups.
            // This couples the Processor to every possible state, reducing modularity slightly (need to add lookup for new states),
            // but it's the most performant and correct way for prediction/netcode.
            
            // For now, we will leave a placeholder hook or minimal logic here, 
            // and assume the velocity was set by our `StatePhysicsUpdateSystem` which runs *BEFORE* the Character Update Group?
            // Actually, `KinematicCharacterUpdateGroup` runs in `FixedStepSimulationSystemGroup`.
            // Our `StatePhysicsUpdateSystem` was configured to run there too.
            // If we want the State Machine to drive velocity, we should set `characterBody.RelativeVelocity` in our system,
            // and then let this Processor just apply Gravity/Grounding adjustments.
            
            // But wait, `HandleVelocityControl` in the sample DOES the movement logic (MoveOnGround, AirMove).
            // So if we want to use the Processor correctly, our StatePhysicsUpdateSystem should probably just SET INPUTS or DESIRED STATE,
            // and this Processor executes the physics.
            
            // Given the prompt "Redesigned for maximum modularity", keeping the logic in independent State Functions is key.
            // We can keep `StatePhysicsUpdateSystem` running *before* the `KinematicCharacterSystem`.
            // It calculates target velocity and writes to `KinematicCharacterBody.RelativeVelocity`.
            // Then `KinematicCharacterSystem` runs, calls this `PhysicsUpdate`, which calls `Update_Grounding`, etc.
            // In `HandleVelocityControl` below, we can apply *constraints* (like ground clamping) or Gravity,
            // but respect the velocity set by our State System?
            
            // Let's try to just apply Gravity and basic constraints here, assuming the "State Logic" set the primary velocity.
            
            // Handle Velocity Modification (Gravity, Drag, etc.)
            HandleVelocityControl(ref context, ref baseContext);

            // 5. Prevent Grounding changes
            KinematicCharacterUtilities.Update_PreventGroundingFromFutureSlopeChange(
                in this,
                ref context,
                ref baseContext,
                CharacterDataAccess.CharacterEntity,
                ref characterBody,
                CharacterDataAccess.CharacterProperties.ValueRO,
                CharacterDataAccess.PhysicsCollider.ValueRO,
                in characterComponent.StepAndSlopeHandling);

            // 6. Ground Pushing
            KinematicCharacterUtilities.Update_GroundPushing(
                in this,
                ref context,
                ref baseContext,
                ref characterBody,
                CharacterDataAccess.CharacterProperties.ValueRO,
                CharacterDataAccess.LocalTransform.ValueRO,
                CharacterDataAccess.DeferredImpulsesBuffer,
                characterComponent.Gravity);

            // 7. Movement & Decollisions (The integration step)
            KinematicCharacterUtilities.Update_MovementAndDecollisions(
                in this,
                ref context,
                ref baseContext,
                CharacterDataAccess.CharacterEntity,
                ref characterBody,
                CharacterDataAccess.CharacterProperties.ValueRO,
                CharacterDataAccess.PhysicsCollider.ValueRO,
                CharacterDataAccess.LocalTransform.ValueRO,
                CharacterDataAccess.VelocityProjectionHits,
                CharacterDataAccess.CharacterHitsBuffer,
                CharacterDataAccess.DeferredImpulsesBuffer,
                ref characterPosition);

            // 8. Moving Platforms
            KinematicCharacterUtilities.Update_MovingPlatformDetection(
                ref baseContext,
                ref characterBody);

            // 9. Parent Momentum
            KinematicCharacterUtilities.Update_ParentMomentum(
                ref baseContext,
                ref characterBody,
                CharacterDataAccess.LocalTransform.ValueRO.Position);

            // 10. Process Hits
            KinematicCharacterUtilities.Update_ProcessStatefulCharacterHits(
                CharacterDataAccess.CharacterHitsBuffer,
                CharacterDataAccess.StatefulHitsBuffer);
        }

        void HandleVelocityControl(ref ModularCharacterUpdateContext context, ref KinematicCharacterUpdateContext baseContext)
        {
            float deltaTime = baseContext.Time.DeltaTime;
            ref KinematicCharacterBody characterBody = ref CharacterDataAccess.CharacterBody.ValueRW;
            ref CharacterMovementBlob movementBlob = ref CharacterDataReference.Blob.Value.Movement;

            if (movementBlob.SystemType == CharacterMovementSystemType.Slime)
            {
                return;
            }

            ModularCharacterComponent modularConfig = GetModularCharacterConfig(in movementBlob);

            // Apply Gravity (if not grounded or handled by state)
            // Our State Functions might handle gravity (e.g. FallState).
            // But if we want a global fallback:
            if (!characterBody.IsGrounded)
            {
                // Only apply if the current state didn't handle it?
                // Or we can rely on State Functions to applying gravity explicitly if they want it.
                // For a robust system, let's say the Processor applies Base Gravity, and states modify it?
                // Or simpler: The Processor applies Gravity, States apply movement.
                
                // For this implementation, let's apply gravity here to ensure it's always consistent.
                CharacterControlUtilities.AccelerateVelocity(
                    ref characterBody.RelativeVelocity,
                    modularConfig.Gravity,
                    deltaTime);
                
                // Drag?
                // CharacterControlUtilities.ApplyDragToVelocity(ref characterBody.RelativeVelocity, deltaTime, characterComponent.AirDrag);
            }
        }

        public void VariableUpdate(ref ModularCharacterUpdateContext context, ref KinematicCharacterUpdateContext baseContext)
        {
            ref KinematicCharacterBody characterBody = ref CharacterDataAccess.CharacterBody.ValueRW;
            ref quaternion characterRotation = ref CharacterDataAccess.LocalTransform.ValueRW.Rotation;

            // Handle Rotation from Parent
            KinematicCharacterUtilities.AddVariableRateRotationFromFixedRateRotation(ref characterRotation, characterBody.RotationFromParent, baseContext.Time.DeltaTime, characterBody.LastPhysicsUpdateDeltaTime);
            
            // Note: We are NOT handling rotation towards move direction here because that is State-Specific logic (in GroundedState).
        }

        #region Callbacks
        public void UpdateGroundingUp(
            ref ModularCharacterUpdateContext context,
            ref KinematicCharacterUpdateContext baseContext)
        {
            ref KinematicCharacterBody characterBody = ref CharacterDataAccess.CharacterBody.ValueRW;
            KinematicCharacterUtilities.Default_UpdateGroundingUp(
                ref characterBody,
                CharacterDataAccess.LocalTransform.ValueRO.Rotation);
        }

        public bool CanCollideWithHit(
            ref ModularCharacterUpdateContext context,
            ref KinematicCharacterUpdateContext baseContext,
            in BasicHit hit)
        {
            var modularComponent = GetModularCharacterConfig(in CharacterDataReference.Blob.Value.Movement);
            if (PhysicsUtilities.HasPhysicsTag(in baseContext.PhysicsWorld, hit.RigidBodyIndex, modularComponent.IgnoreCollisionsTag))
                return false;
            return PhysicsUtilities.IsCollidable(hit.Material);
        }

        public bool IsGroundedOnHit(
            ref ModularCharacterUpdateContext context,
            ref KinematicCharacterUpdateContext baseContext,
            in BasicHit hit,
            int groundingEvaluationType)
        {
            ModularCharacterComponent component = GetModularCharacterConfig(in CharacterDataReference.Blob.Value.Movement);
            
            if (PhysicsUtilities.HasPhysicsTag(in baseContext.PhysicsWorld, hit.RigidBodyIndex, component.IgnoreGroundingTag))
                return false;

            return KinematicCharacterUtilities.Default_IsGroundedOnHit(
                in this,
                ref context,
                ref baseContext,
                CharacterDataAccess.CharacterEntity,
                CharacterDataAccess.PhysicsCollider.ValueRO,
                CharacterDataAccess.CharacterBody.ValueRO,
                CharacterDataAccess.CharacterProperties.ValueRO,
                in hit,
                in component.StepAndSlopeHandling,
                groundingEvaluationType);
        }

        public void OnMovementHit(
            ref ModularCharacterUpdateContext context,
            ref KinematicCharacterUpdateContext baseContext,
            ref KinematicCharacterHit hit,
            ref float3 remainingMovementDirection,
            ref float remainingMovementLength,
            float3 originalVelocityDirection,
            float hitDistance)
        {
            ref KinematicCharacterBody characterBody = ref CharacterDataAccess.CharacterBody.ValueRW;
            ref float3 characterPosition = ref CharacterDataAccess.LocalTransform.ValueRW.Position;
            ModularCharacterComponent component = GetModularCharacterConfig(in CharacterDataReference.Blob.Value.Movement);

            KinematicCharacterUtilities.Default_OnMovementHit(
                in this,
                ref context,
                ref baseContext,
                ref characterBody,
                CharacterDataAccess.CharacterEntity,
                CharacterDataAccess.CharacterProperties.ValueRO,
                CharacterDataAccess.PhysicsCollider.ValueRO,
                CharacterDataAccess.LocalTransform.ValueRO,
                ref characterPosition,
                CharacterDataAccess.VelocityProjectionHits,
                ref hit,
                ref remainingMovementDirection,
                ref remainingMovementLength,
                originalVelocityDirection,
                hitDistance,
                component.StepAndSlopeHandling.StepHandling,
                component.StepAndSlopeHandling.MaxStepHeight,
                component.StepAndSlopeHandling.CharacterWidthForStepGroundingCheck);
        }

        public void OverrideDynamicHitMasses(
            ref ModularCharacterUpdateContext context,
            ref KinematicCharacterUpdateContext baseContext,
            ref PhysicsMass characterMass,
            ref PhysicsMass otherMass,
            BasicHit hit)
        {
        }

        public void ProjectVelocityOnHits(
            ref ModularCharacterUpdateContext context,
            ref KinematicCharacterUpdateContext baseContext,
            ref float3 velocity,
            ref bool characterIsGrounded,
            ref BasicHit characterGroundHit,
            in DynamicBuffer<KinematicVelocityProjectionHit> velocityProjectionHits,
            float3 originalVelocityDirection)
        {
            ModularCharacterComponent component = GetModularCharacterConfig(in CharacterDataReference.Blob.Value.Movement);

            KinematicCharacterUtilities.Default_ProjectVelocityOnHits(
                ref velocity,
                ref characterIsGrounded,
                ref characterGroundHit,
                in velocityProjectionHits,
                originalVelocityDirection,
                component.StepAndSlopeHandling.ConstrainVelocityToGroundPlane,
                in CharacterDataAccess.CharacterBody.ValueRO);
        }
        #endregion

        static ModularCharacterComponent GetModularCharacterConfig(in CharacterMovementBlob movement)
        {
            return movement.SystemType == CharacterMovementSystemType.Slime
                ? movement.Slime.ModularCharacterConfig
                : movement.Humanoid.ModularCharacterConfig;
        }
    }
}
