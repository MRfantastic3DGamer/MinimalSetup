using System;
using AI.AIRuntimeDataModels.Factories;
using System.Runtime.CompilerServices;
using Unity.Mathematics;

// ReSharper disable InconsistentNaming

namespace AI.AIRuntimeDataModels
{
    public struct Belief : IEquatable<Belief>
    {
        public ushort QueryIndex;
        public UtilityAIResultField Field;
        public BeliefCondition Condition;

        public UtilityAIValue TargetValue;
        
        public bool UseHysteresis;
        public float HysteresisDelta;

        public bool HasValidQueryIndex =>
            QueryIndex != ActuatorQueryBinding.InvalidQueryDefinitionIndex;

        public Belief(ushort queryIndex, UtilityAIResultField field, BeliefCondition condition, UtilityAIValue targetValue,
            bool useHysteresis = false, float hysteresisDelta = 0f)
        {
            QueryIndex = queryIndex;
            Field = field;
            Condition = condition;
            TargetValue = targetValue;
            UseHysteresis = useHysteresis;
            HysteresisDelta = hysteresisDelta;
        }

        public static bool Evaluate(in Belief belief, in UtilityAIQueryResult result)
        {
            var value = UtilityAIResultFieldReader.ReadField(belief.Field, in result);
            return Compare(value, belief.Condition, belief.TargetValue);
        }
        
        /// <summary>
        /// Evaluates the belief with an optional hysteresis relaxation.
        /// When applyHysteresis is true and UseHysteresis is enabled, the comparison
        /// threshold is relaxed by HysteresisDelta to prevent rapid switching.
        /// </summary>
        public static bool Evaluate(in Belief belief, in UtilityAIQueryResult result, bool applyHysteresis)
        {
            var value = UtilityAIResultFieldReader.ReadField(belief.Field, in result);
            float delta = (applyHysteresis && belief.UseHysteresis) ? belief.HysteresisDelta : 0f;
            return Compare(value, belief.Condition, belief.TargetValue, delta);
        }
        
        public bool Evaluate(in UtilityAIQueryResult result)
        {
            return Evaluate(this, result);
        }
        
        public bool Evaluate(in UtilityAIQueryResult result, bool applyHysteresis)
        {
            return Evaluate(this, result, applyHysteresis);
        }
        
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static bool Compare(UtilityAIValue result, BeliefCondition cond, UtilityAIValue target, float hysteresisDelta = 0f)
        {
            // Special case: InRange condition allows scalar result with range target
            if (cond == BeliefCondition.InRange)
            {
                if (result.IsRange)
                {
                    float2 resultRange = result.Float2Value;
                    float2 targetRange = target.Float2Value;
                    return resultRange.x >= targetRange.x - hysteresisDelta
                        && resultRange.y <= targetRange.y + hysteresisDelta;
                }
                else if (!result.IsVector && target.IsRange)
                {
                    float resultValue = result.FloatValue;
                    float2 targetRange = target.Float2Value;
                    return resultValue >= targetRange.x - hysteresisDelta
                        && resultValue <= targetRange.y + hysteresisDelta;
                }
                return false;
            }
            
            // 1. Safety: If types don't match (e.g. comparing Count to Position), fail or return false.
            if (result.IsEntityId || target.IsEntityId)
            {
                if (!result.IsEntityId || !target.IsEntityId)
                {
                    return false;
                }

                return cond switch
                {
                    BeliefCondition.Equal => result.EntityIdValue == target.EntityIdValue,
                    BeliefCondition.NotEqual => result.EntityIdValue != target.EntityIdValue,
                    _ => false,
                };
            }

            if (result.IsVector != target.IsVector || result.IsRange != target.IsRange) 
            {
                return false; 
            }

            // 2. Vector Comparison (Positions)
            if (result.IsVector)
            {
                float distSq = math.distancesq(result.Float3Value, target.Float3Value);
        
                // 0.0001f * 0.0001f because we are comparing squared distance
                const float epsilonSq = 1e-8f; 

                return cond switch
                {
                    BeliefCondition.Equal => distSq < epsilonSq,
                    BeliefCondition.NotEqual => distSq >= epsilonSq,
                    _ => false
                };
            }

            // 3. Range Comparison (float2 - min/max range)
            if (result.IsRange)
            {
                // For other conditions with ranges, compare as float2
                float2 r = result.Float2Value;
                float2 t = target.Float2Value;
                
                return cond switch
                {
                    BeliefCondition.Equal => math.all(math.abs(r - t) < 0.0001f),
                    BeliefCondition.NotEqual => !math.all(math.abs(r - t) < 0.0001f),
                    _ => false
                };
            }
            
            // 4. Scalar Comparison (Floats/Ints/Bools)
            // When hysteresisDelta > 0, thresholds are relaxed so a previously-satisfied
            // condition remains satisfied slightly beyond its strict boundary.
            var r_scalar = result.FloatValue;
            var t_scalar = target.FloatValue;

            return cond switch
            {
                BeliefCondition.GreaterThan    => r_scalar > t_scalar - hysteresisDelta,
                BeliefCondition.GreaterOrEqual => r_scalar >= t_scalar - hysteresisDelta,
                BeliefCondition.LessThan       => r_scalar < t_scalar + hysteresisDelta,
                BeliefCondition.LessOrEqual    => r_scalar <= t_scalar + hysteresisDelta,
                BeliefCondition.Equal          => math.abs(r_scalar - t_scalar) < 0.0001f + hysteresisDelta,
                BeliefCondition.NotEqual       => math.abs(r_scalar - t_scalar) > math.max(0f, 0.0001f - hysteresisDelta),
                _ => false
            };
        }

        public bool Equals(Belief other)
        {
            return QueryIndex == other.QueryIndex && Field == other.Field && Condition == other.Condition && TargetValue.Equals(other.TargetValue);
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(QueryIndex, (int)Field, (int)Condition, TargetValue);
        }
    }
    
    [Serializable]
    public struct UtilityAIValue : IEquatable<UtilityAIValue>
    {
        // The scalar value (used for counts, distances, bools 0f/1f)
        public int IntValue => (int)Float3Value.x;
        public float FloatValue => Float3Value.x;
        public float2 Float2Value => Float3Value.xy;
    
        // The vector value (used for positions)
        public float3 Float3Value;
    
        // Helper to know which one to pick (optional, but good for debugging/graphs)
        public bool IsVector;
        public bool IsRange;
        public bool IsEntityId;
        public ulong EntityIdValue;

        // Constructors
        public UtilityAIValue(float value) 
        {
            Float3Value = new float3(value, 0f, 0f);
            IsVector = false;
            IsRange = false;
            IsEntityId = false;
            EntityIdValue = 0UL;
        }

        public UtilityAIValue(float3 float3) 
        {
            Float3Value = float3;
            IsVector = true;
            IsRange = false;
            IsEntityId = false;
            EntityIdValue = 0UL;
        }
        
        public UtilityAIValue(float2 float2) 
        {
            Float3Value = new float3(float2, 0f);
            IsVector = false;
            IsRange = true;
            IsEntityId = false;
            EntityIdValue = 0UL;
        }

        public UtilityAIValue(ulong entityId)
        {
            Float3Value = default;
            IsVector = false;
            IsRange = false;
            IsEntityId = true;
            EntityIdValue = entityId;
        }
    
        public UtilityAIValue(int value) : this((float)value) { }
        public UtilityAIValue(bool value) : this(value ? 1f : 0f) { }

        // Implicit conversions for cleaner code usage
        public static implicit operator UtilityAIValue(float v) => new(v);
        public static implicit operator UtilityAIValue(int v) => new(v);
        public static implicit operator UtilityAIValue(bool v) => new(v);
        public static implicit operator UtilityAIValue(float3 v) => new(v);

        public bool Equals(UtilityAIValue other)
        {
            return FloatValue.Equals(other.FloatValue) && Float3Value.Equals(other.Float3Value) && IsVector == other.IsVector && IsRange == other.IsRange;
        }
        
        public override int GetHashCode()
        {
            return HashCode.Combine(FloatValue, Float3Value, IsVector, IsRange);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public UtilityAIValue Normalize(UtilityAIValue minValue, UtilityAIValue maxValue)
        {
            if (IsVector)
            {
                float3 range = maxValue.Float3Value - minValue.Float3Value;
        
                float3 normalizedVec = new float3(
                    range.x != 0 ? (Float3Value.x - minValue.Float3Value.x) / range.x : 0,
                    range.y != 0 ? (Float3Value.y - minValue.Float3Value.y) / range.y : 0,
                    range.z != 0 ? (Float3Value.z - minValue.Float3Value.z) / range.z : 0
                );

                return new UtilityAIValue(math.saturate(normalizedVec));
            }
            else if (IsRange)
            {
                float2 range = maxValue.Float2Value - minValue.Float2Value;
                
                float2 normalizedVec = new float2(
                    range.x != 0 ? (Float3Value.x - minValue.Float3Value.x) / range.x : 0,
                    range.y != 0 ? (Float3Value.y - minValue.Float3Value.y) / range.y : 0
                );

                return new UtilityAIValue(math.saturate(normalizedVec));
            }
            else
            {
                float range = maxValue.FloatValue - minValue.FloatValue;
        
                if (math.abs(range) < 1e-6f) 
                    return new UtilityAIValue(0f);

                float normalizedScalar = (FloatValue - minValue.FloatValue) / range;
                return new UtilityAIValue(math.saturate(normalizedScalar));
            }
        }
    }
    
    public static class UtilityAIResultFieldReader
    {
        public static UtilityAIValue ReadField(UtilityAIResultField field, in UtilityAIQueryResult result)
        {
            if (field == UtilityAIResultField.None)
                return default;

            if (ActuatorVariableFieldCatalog.TryRead(field, in result, out UtilityAIValue actuatorValue))
            {
                return actuatorValue;
            }

            try
            {
                return UtilityAIResultFieldMeta.GetSemantic(field) switch
                {
                    UtilityAIResultFieldSemantic.Position =>
                        result.TryGetPosition(out var pos) ? new UtilityAIValue(pos) : default,

                    UtilityAIResultFieldSemantic.Distance =>
                        result.TryGetDistance(out var dist) ? new UtilityAIValue(dist) : default,

                    UtilityAIResultFieldSemantic.Rotation =>
                        result.TryGetRotation(out var rot) ? new UtilityAIValue(rot) : default,

                    UtilityAIResultFieldSemantic.MatchCount =>
                        result.TryGetMatchCount(out var count) ? new UtilityAIValue(count) : default,

                    UtilityAIResultFieldSemantic.ThreatValue =>
                        result.TryGetThreatValue(out var threat) ? new UtilityAIValue(threat) : default,

                    UtilityAIResultFieldSemantic.EntityId =>
                        result.TryGetEntityId(out var entityId)
                            ? new UtilityAIValue(entityId)
                            : default,

                    UtilityAIResultFieldSemantic.SurvivalSatiety =>
                        result.As<SurvivalStats>(UtilityAIResultType.SurvivalStats).Satiety,
                    UtilityAIResultFieldSemantic.SurvivalHydration =>
                        result.As<SurvivalStats>(UtilityAIResultType.SurvivalStats).Hydration,
                    UtilityAIResultFieldSemantic.SurvivalEnergy =>
                        result.As<SurvivalStats>(UtilityAIResultType.SurvivalStats).Energy,
                    UtilityAIResultFieldSemantic.SurvivalVitality =>
                        result.As<SurvivalStats>(UtilityAIResultType.SurvivalStats).Vitality,
                    UtilityAIResultFieldSemantic.SurvivalIsCritical =>
                        result.As<SurvivalStats>(UtilityAIResultType.SurvivalStats).IsCritical,

                    UtilityAIResultFieldSemantic.EnvironmentalTemperature =>
                        result.As<EnvironmentalStats>(UtilityAIResultType.EnvironmentalStats).Temperature,
                    UtilityAIResultFieldSemantic.EnvironmentalCleanliness =>
                        result.As<EnvironmentalStats>(UtilityAIResultType.EnvironmentalStats).Cleanliness,
                    UtilityAIResultFieldSemantic.EnvironmentalOxygen =>
                        result.As<EnvironmentalStats>(UtilityAIResultType.EnvironmentalStats).Oxygen,
                    UtilityAIResultFieldSemantic.EnvironmentalToxicity =>
                        result.As<EnvironmentalStats>(UtilityAIResultType.EnvironmentalStats).Toxicity,

                    UtilityAIResultFieldSemantic.PsychologicalCuriosity =>
                        result.As<PsychologicalStats>(UtilityAIResultType.PsychologicalStats).Curiosity,
                    UtilityAIResultFieldSemantic.PsychologicalStress =>
                        result.As<PsychologicalStats>(UtilityAIResultType.PsychologicalStats).Stress,
                    UtilityAIResultFieldSemantic.PsychologicalAggression =>
                        result.As<PsychologicalStats>(UtilityAIResultType.PsychologicalStats).Aggression,
                    UtilityAIResultFieldSemantic.PsychologicalSocialBattery =>
                        result.As<PsychologicalStats>(UtilityAIResultType.PsychologicalStats).SocialBattery,
                    UtilityAIResultFieldSemantic.PsychologicalComfort =>
                        result.As<PsychologicalStats>(UtilityAIResultType.PsychologicalStats).Comfort,
                    UtilityAIResultFieldSemantic.PsychologicalCraving =>
                        result.As<PsychologicalStats>(UtilityAIResultType.PsychologicalStats).Craving,

                    UtilityAIResultFieldSemantic.ItemContainerValue =>
                        result.As<ItemContainerResultData>(UtilityAIResultType.ItemContainerResult).Value,
                    UtilityAIResultFieldSemantic.ItemContainerHasMatch =>
                        result.As<ItemContainerResultData>(UtilityAIResultType.ItemContainerResult).HasMatch,
                    UtilityAIResultFieldSemantic.ItemContainerMatchedType =>
                        result.As<ItemContainerResultData>(UtilityAIResultType.ItemContainerResult).MatchedItemTypeId,
                    UtilityAIResultFieldSemantic.ItemContainerMatchedBone =>
                        result.As<ItemContainerResultData>(UtilityAIResultType.ItemContainerResult).MatchedBoneTypeId,

                    UtilityAIResultFieldSemantic.AverageAgentPerceivedPower =>
                        result.As<AverageAgentData>(UtilityAIResultType.AverageAgent).PerceivedPower,

                    UtilityAIResultFieldSemantic.InteractionSlotType =>
                        TryGetInteractionSlotData(in result, out var slotTypeData)
                            ? (int)slotTypeData.Type
                            : default,
                    UtilityAIResultFieldSemantic.InteractionSlotState =>
                        TryGetInteractionSlotData(in result, out var slotStateData)
                            ? (int)slotStateData.SlotAllocationState
                            : default,
                    UtilityAIResultFieldSemantic.InteractionSlotIndex =>
                        TryGetInteractionSlotData(in result, out var slotIndexData)
                            ? slotIndexData.SlotIndex
                            : default,
                    UtilityAIResultFieldSemantic.InteractionState =>
                        TryGetInteractionSlotData(in result, out var interactionStateData)
                            ? (int)interactionStateData.InteractionState
                            : default,

                    UtilityAIResultFieldSemantic.MechanismIsValid =>
                        result.As<MechanismResultData>(UtilityAIResultType.Mechanism).IsValid,
                    UtilityAIResultFieldSemantic.MechanismStableStateId =>
                        result.As<MechanismResultData>(UtilityAIResultType.Mechanism).StableStateId,
                    UtilityAIResultFieldSemantic.MechanismPhase =>
                        (int)result.As<MechanismResultData>(UtilityAIResultType.Mechanism).Phase,
                    UtilityAIResultFieldSemantic.MechanismTargetStableStateId =>
                        result.As<MechanismResultData>(UtilityAIResultType.Mechanism).TargetStableStateId,
                    UtilityAIResultFieldSemantic.MechanismIdHash =>
                        result.As<MechanismResultData>(UtilityAIResultType.Mechanism).MechanismIdHash,
                    UtilityAIResultFieldSemantic.MechanismSlotIdHash =>
                        result.As<MechanismInteractionSlotResultData>(UtilityAIResultType.MechanismInteractionSlot)
                            .SlotIdHash,
                    UtilityAIResultFieldSemantic.MechanismSlotTargetStableStateId =>
                        result.As<MechanismInteractionSlotResultData>(UtilityAIResultType.MechanismInteractionSlot)
                            .TargetStableStateId,

                    UtilityAIResultFieldSemantic.RadialSweepRadius =>
                        result.As<RadialSweepThreatData>(UtilityAIResultType.RadialSweepThreat).Radius,
                    UtilityAIResultFieldSemantic.RadialSweepRotation =>
                        result.TryGetRotation(out var radialRot)
                            ? new UtilityAIValue(radialRot)
                            : default,
                    UtilityAIResultFieldSemantic.RadialSweepSpeed =>
                        result.As<RadialSweepThreatData>(UtilityAIResultType.RadialSweepThreat).Speed,

                    UtilityAIResultFieldSemantic.AOEThreatExplosionRadius =>
                        result.As<AOEThreatData>(UtilityAIResultType.AOEThreat).ExplosionRadius,
                    UtilityAIResultFieldSemantic.AOEThreatSpeed =>
                        result.As<AOEThreatData>(UtilityAIResultType.AOEThreat).Speed,
                    UtilityAIResultFieldSemantic.AOEThreatExplosionTime =>
                        result.As<AOEThreatData>(UtilityAIResultType.AOEThreat).ExplosionTime,

                    UtilityAIResultFieldSemantic.ThrustThreatSpeed =>
                        result.As<ThrustThreatData>(UtilityAIResultType.ThrustThreat).Speed,
                    UtilityAIResultFieldSemantic.ThrustThreatExplosionTime =>
                        result.As<ThrustThreatData>(UtilityAIResultType.ThrustThreat).ExplosionTime,
                    UtilityAIResultFieldSemantic.ThrustThreatWeaponSize =>
                        result.As<ThrustThreatData>(UtilityAIResultType.ThrustThreat).WeaponSize,

                    UtilityAIResultFieldSemantic.NotificationType =>
                        (int)result.As<NotificationResultData>(UtilityAIResultType.Notification).type,
                    UtilityAIResultFieldSemantic.NotificationHelpUrgency =>
                        result.As<NotificationResultData>(UtilityAIResultType.Notification).Urgency,
                    UtilityAIResultFieldSemantic.NotificationHelpRequestThreateningPosition =>
                        result.TryGetHelpRequestThreateningPosition(out var threateningPos)
                            ? new UtilityAIValue(threateningPos)
                            : default,
                    UtilityAIResultFieldSemantic.NotificationHelpRequestThreateningDistance =>
                        result.As<NotificationResultData>(UtilityAIResultType.Notification).HelpRequestData.ThreateningDistance,

                    UtilityAIResultFieldSemantic.WorkpostPriority =>
                        result.AsUnsafe<WorkpostResultData>().Priority,
                    UtilityAIResultFieldSemantic.WorkpostVariant =>
                        result.AsUnsafe<WorkpostResultData>().Variant,
                    UtilityAIResultFieldSemantic.WorkpostPathIndex =>
                        result.AsUnsafe<WorkpostResultData>().PathNameHash,
                    UtilityAIResultFieldSemantic.WorkpostType =>
                        (int)result.AsUnsafe<WorkpostResultData>().Type,
                    UtilityAIResultFieldSemantic.WorkpostIsValid =>
                        result.AsUnsafe<WorkpostResultData>().HasWorkpost,

                    UtilityAIResultFieldSemantic.SchedulePathIndex =>
                        result.AsUnsafe<ScheduleResultData>().PathIndex,
                    UtilityAIResultFieldSemantic.ScheduleStepCount =>
                        result.AsUnsafe<ScheduleResultData>().StepCount,
                    UtilityAIResultFieldSemantic.ScheduleIsValid =>
                        result.AsUnsafe<ScheduleResultData>().HasPath,
                    UtilityAIResultFieldSemantic.SchedulePathHash =>
                        result.ResultType == UtilityAIResultType.ScheduleStep
                            ? (float)result.AsUnsafe<ScheduleStepResultData>().PathNameHash
                            : (float)result.AsUnsafe<ScheduleResultData>().PathNameHash,

                    UtilityAIResultFieldSemantic.ScheduleStepIndex =>
                        result.AsUnsafe<ScheduleStepResultData>().StepIndex,
                    UtilityAIResultFieldSemantic.ScheduleStepRotation =>
                        result.TryGetRotation(out var stepRot)
                            ? new UtilityAIValue(stepRot)
                            : default,
                    UtilityAIResultFieldSemantic.ScheduleStepIsValid =>
                        result.AsUnsafe<ScheduleStepResultData>().HasStep,

                    UtilityAIResultFieldSemantic.SensedAgentMemoryPerception =>
                        result.As<SensedAgentMemoryResultData>(UtilityAIResultType.SensedAgentMemory).Perception,
                    UtilityAIResultFieldSemantic.SensedAgentMemoryIsVisible =>
                        result.As<SensedAgentMemoryResultData>(UtilityAIResultType.SensedAgentMemory).IsVisibleNow,

                    UtilityAIResultFieldSemantic.PersonalMemoryMatches =>
                        result.AsUnsafe<PersonalMemoryMatchResultData>().MatchesValue,

                    UtilityAIResultFieldSemantic.ActuatorStateIsValid =>
                        result.As<ActuatorStateResultData>(UtilityAIResultType.ActuatorState).IsValidResult,
                    UtilityAIResultFieldSemantic.ActuatorStateType =>
                        (int)result.As<ActuatorStateResultData>(UtilityAIResultType.ActuatorState).ActuatorTypeValue,
                    UtilityAIResultFieldSemantic.ActuatorStateHasActiveAction =>
                        result.As<ActuatorStateResultData>(UtilityAIResultType.ActuatorState).HasActiveActionValue,
                    UtilityAIResultFieldSemantic.ActuatorStateTimeInAction =>
                        result.As<ActuatorStateResultData>(UtilityAIResultType.ActuatorState).TimeInAction,
                    UtilityAIResultFieldSemantic.ActuatorStateActuatorTime =>
                        result.As<ActuatorStateResultData>(UtilityAIResultType.ActuatorState).GetDerivedActuatorTime(),
                    UtilityAIResultFieldSemantic.ActuatorStateConfiguredDuration =>
                        result.As<ActuatorStateResultData>(UtilityAIResultType.ActuatorState).GetDerivedConfiguredDuration(),
                    UtilityAIResultFieldSemantic.ActuatorStateIsComplete =>
                        result.As<ActuatorStateResultData>(UtilityAIResultType.ActuatorState).IsCompleteValue,
                    UtilityAIResultFieldSemantic.ActuatorStatePreventInterruption =>
                        result.As<ActuatorStateResultData>(UtilityAIResultType.ActuatorState).PreventInterruptionValue,
                    UtilityAIResultFieldSemantic.ActuatorStateInstanceId =>
                        result.As<ActuatorStateResultData>(UtilityAIResultType.ActuatorState).ActuatorInstanceId,
                    UtilityAIResultFieldSemantic.ActuatorStateActionVariant =>
                        result.As<ActuatorStateResultData>(UtilityAIResultType.ActuatorState).ActionVariant,

                    UtilityAIResultFieldSemantic.MovementStateIsValid =>
                        result.As<MovementStateResultData>(UtilityAIResultType.MovementState).IsValidResult,
                    UtilityAIResultFieldSemantic.MovementStateCurrentState =>
                        (int)result.As<MovementStateResultData>(UtilityAIResultType.MovementState).CurrentStateValue,
                    UtilityAIResultFieldSemantic.MovementStatePreviousState =>
                        (int)result.As<MovementStateResultData>(UtilityAIResultType.MovementState).PreviousStateValue,
                    UtilityAIResultFieldSemantic.MovementStateTimeInState =>
                        result.As<MovementStateResultData>(UtilityAIResultType.MovementState).TimeInState,
                    UtilityAIResultFieldSemantic.MovementStateJumpBufferTimer =>
                        result.As<MovementStateResultData>(UtilityAIResultType.MovementState).JumpBufferTimer,
                    UtilityAIResultFieldSemantic.MovementStateMovementInputMagnitude =>
                        result.As<MovementStateResultData>(UtilityAIResultType.MovementState).MovementInputMagnitude,
                    UtilityAIResultFieldSemantic.MovementStateIsSprinting =>
                        result.As<MovementStateResultData>(UtilityAIResultType.MovementState).IsSprintingValue,
                    UtilityAIResultFieldSemantic.MovementStateIsRunning =>
                        result.As<MovementStateResultData>(UtilityAIResultType.MovementState).IsRunningValue,
                    UtilityAIResultFieldSemantic.MovementStateStatePhase =>
                        result.As<MovementStateResultData>(UtilityAIResultType.MovementState).StatePhase,
                    UtilityAIResultFieldSemantic.MovementStateStateTime =>
                        result.As<MovementStateResultData>(UtilityAIResultType.MovementState).StateTime,
                    UtilityAIResultFieldSemantic.MovementStateStateScalar =>
                        result.As<MovementStateResultData>(UtilityAIResultType.MovementState).StateScalar,
                    UtilityAIResultFieldSemantic.MovementStateVerticalVelocity =>
                        result.As<MovementStateResultData>(UtilityAIResultType.MovementState).VerticalVelocity,

                    _ => default,
                };
            }
            catch (Exception e)
            {
                Console.WriteLine("#IGNORE#" + e);
            }

            return default;
        }

        private static bool TryGetInteractionSlotData(in UtilityAIQueryResult result, out InteractionSlotData slot)
        {
            if (result.ResultType == UtilityAIResultType.InteractionSlot)
            {
                slot = result.As<InteractionSlotData>(UtilityAIResultType.InteractionSlot);
                return true;
            }

            if (result.ResultType == UtilityAIResultType.MechanismInteractionSlot)
            {
                slot = result.As<MechanismInteractionSlotResultData>(UtilityAIResultType.MechanismInteractionSlot)
                    .ToInteractionSlotData();
                return true;
            }

            slot = default;
            return false;
        }
    }

    /// <summary>
    /// Identifies which slice of a <see cref="UtilityAIQueryResult"/> to read.
    /// Integers are persisted in baked blobs, ScriptableObjects, and character graphs — every member has an explicit value.
    /// <para>Ranges: 0 = None; 1–99 = frozen legacy; 100–199 = reserved; 200–219 = canonical pooled fields; 220+ = reserved.</para>
    /// <para>Pooled fields (<see cref="Position"/>, <see cref="Distance"/>, …) dispatch on <see cref="UtilityAIQueryResult.ResultType"/>.</para>
    /// </summary>
    public enum UtilityAIResultField
    {
        None = 0,

        // --- 1–15: Self stats (survival, environmental, psychological) ---
        /// <summary>Survival satiety [0,1]. Result: <see cref="UtilityAIResultType.SurvivalStats"/>.</summary>
        SurvivalSatiety = 1,
        SurvivalHydration = 2,
        SurvivalEnergy = 3,
        SurvivalVitality = 4,
        SurvivalIsCritical = 5,
        EnvironmentalTemperature = 6,
        EnvironmentalCleanliness = 7,
        EnvironmentalOxygen = 8,
        EnvironmentalToxicity = 9,
        PsychologicalCuriosity = 10,
        PsychologicalStress = 11,
        PsychologicalAggression = 12,
        PsychologicalSocialBattery = 13,
        PsychologicalComfort = 14,
        PsychologicalCraving = 15,

        // --- 16–23: Item container ---
        ItemContainerValue = 16,
        ItemContainerHasMatch = 17,
        ItemContainerMatchedType = 18,
        ItemContainerMatchedBone = 19,
        [Obsolete("Use ItemContainerValue.")]
        InventoryCount = 20,
        [Obsolete("Use ItemContainerHasMatch.")]
        EquipmentIsEquipped = 21,
        [Obsolete("Use ItemContainerHasMatch with MatchBone query.")]
        EquipmentLeftHand = 22,
        [Obsolete("Use ItemContainerHasMatch with MatchBone query.")]
        EquipmentRightHand = 23,

        // --- 24–33: Legacy spatial item/agent (use canonical 200–202) ---
        [Obsolete("Use Distance.")]
        ClosestItemDistance = 24,
        [Obsolete("Use Distance.")]
        AverageItemDistance = 25,
        [Obsolete("Use Position.")]
        ClosestItemPosition = 26,
        [Obsolete("Use Position.")]
        AverageItemPosition = 27,
        [Obsolete("Use MatchCount.")]
        ItemsCount = 28,
        [Obsolete("Use Distance.")]
        ClosestAgentDistance = 29,
        [Obsolete("Use Distance.")]
        AverageAgentDistance = 30,
        [Obsolete("Use Position.")]
        ClosestAgentPosition = 31,
        [Obsolete("Use Position.")]
        AverageAgentPosition = 32,
        [Obsolete("Use MatchCount.")]
        AgentsCount = 33,

        // --- 34–39: Interaction slot ---
        [Obsolete("Use Distance.")]
        InteractionSlotDistance = 34,
        [Obsolete("Use Position.")]
        InteractionSlotPosition = 35,
        InteractionSlotType = 36,
        InteractionSlotState = 37,
        InteractionSlotIndex = 38,
        InteractionState = 39,

        // --- 40: Positioning ---
        [Obsolete("Use Position.")]
        HidingPosition = 40,

        // --- 41–55: Threat ---
        [Obsolete("Use Position.")]
        RadialSweepCenter = 41,
        RadialSweepRadius = 42,
        RadialSweepRotation = 43,
        RadialSweepSpeed = 44,
        [Obsolete("Use ThreatValue.")]
        RadialSweepThreatValue = 45,
        [Obsolete("Use Position.")]
        AOEThreatCenter = 46,
        AOEThreatExplosionRadius = 47,
        AOEThreatSpeed = 48,
        AOEThreatExplosionTime = 49,
        [Obsolete("Use ThreatValue.")]
        AOEThreatValue = 50,
        [Obsolete("Use Position.")]
        ThrustThreatCenter = 51,
        ThrustThreatSpeed = 52,
        ThrustThreatExplosionTime = 53,
        ThrustThreatWeaponSize = 54,
        [Obsolete("Use ThreatValue.")]
        ThrustThreatValue = 55,

        // --- 56–60: Notification ---
        [Obsolete("Use Position.")]
        NotificationPosition = 56,
        NotificationType = 57,
        NotificationHelpUrgency = 58,
        NotificationHelpRequestThreateningPosition = 59,
        NotificationHelpRequestThreateningDistance = 60,

        // --- 61–67: Workpost ---
        [Obsolete("Use Position.")]
        WorkpostPosition = 61,
        [Obsolete("Use Distance.")]
        WorkpostDistance = 62,
        WorkpostPriority = 63,
        WorkpostVariant = 64,
        WorkpostPathIndex = 65,
        WorkpostType = 66,
        WorkpostIsValid = 67,

        // --- 68–71: Schedule ---
        SchedulePathIndex = 68,
        ScheduleStepCount = 69,
        ScheduleIsValid = 70,
        SchedulePathHash = 71,

        // --- 100–105: Schedule step ---
        ScheduleStepIndex = 100,
        ScheduleStepRotation = 101,
        ScheduleStepIsValid = 105,

        // --- 106–112: Mechanism ---
        MechanismIsValid = 106,
        MechanismStableStateId = 107,
        MechanismPhase = 108,
        MechanismTargetStableStateId = 109,
        MechanismIdHash = 110,
        MechanismSlotIdHash = 111,
        MechanismSlotTargetStableStateId = 112,

        /// <summary>Mean or max perceived power from average sensed-agent query.</summary>
        AverageAgentPerceivedPower = 72,

        // --- 73–77: Memory ---
        SensedAgentMemoryPerception = 73,
        [Obsolete("Use Position.")]
        SensedAgentMemoryLastViewedPosition = 74,
        [Obsolete("Use Distance.")]
        SensedAgentMemoryDistance = 75,
        SensedAgentMemoryIsVisible = 76,
        PersonalMemoryMatches = 77,

        // --- 78–87: Actuator state ---
        ActuatorStateIsValid = 78,
        ActuatorStateType = 79,
        ActuatorStateHasActiveAction = 80,
        ActuatorStateTimeInAction = 81,
        ActuatorStateActuatorTime = 82,
        ActuatorStateConfiguredDuration = 83,
        ActuatorStateIsComplete = 84,
        ActuatorStatePreventInterruption = 85,
        ActuatorStateInstanceId = 86,
        ActuatorStateActionVariant = 87,

        // --- 88–99: Movement state ---
        MovementStateIsValid = 88,
        MovementStateCurrentState = 89,
        MovementStatePreviousState = 90,
        MovementStateTimeInState = 91,
        MovementStateJumpBufferTimer = 92,
        MovementStateMovementInputMagnitude = 93,
        MovementStateIsSprinting = 94,
        MovementStateIsRunning = 95,
        MovementStateStatePhase = 96,
        MovementStateStateTime = 97,
        MovementStateStateScalar = 98,
        MovementStateVerticalVelocity = 99,

        // --- 220–255: Actuator runtime variable fields (see ActuatorVariableFieldCatalog) ---
        ActuatorVar_Wait_TimeWaited = 220,
        ActuatorVar_Wait_IsComplete = 221,
        ActuatorVar_Wait_PrepPhase = 255,
        ActuatorVar_PlayAnimation_ElapsedTime = 222,
        ActuatorVar_PlayAnimation_HitboxWindowActive = 223,
        ActuatorVar_Block_TimeElapsed = 224,
        ActuatorVar_Block_IsComplete = 225,
        ActuatorVar_Block_WasNotificationSet = 226,
        ActuatorVar_Block_LastUrgency = 227,
        ActuatorVar_Block_ClearNotificationOnExit = 228,
        ActuatorVar_SendNotification_TimeWaited = 229,
        ActuatorVar_SendNotification_IsComplete = 230,
        ActuatorVar_SendNotification_NotificationSet = 231,
        ActuatorVar_FollowSchedule_CurrentStepIndex = 232,
        ActuatorVar_FollowSchedule_TimeAtStep = 233,
        ActuatorVar_FollowSchedule_ReachedStep = 234,
        ActuatorVar_FollowSchedule_StepLoopPathHashCache = 235,
        ActuatorVar_Navigate_CurrentDestination = 236,
        ActuatorVar_Navigate_TimeSinceDestinationUpdate = 237,
        ActuatorVar_Navigate_IsNavigating = 238,
        ActuatorVar_Navigate_HasReachedDestination = 239,
        ActuatorVar_Navigate_LastDistanceToTarget = 240,
        ActuatorVar_Eat_Phase = 241,
        ActuatorVar_Eat_CurrentDestination = 242,
        ActuatorVar_Eat_TimeSinceDestinationUpdate = 243,
        ActuatorVar_Eat_IsNavigating = 244,
        ActuatorVar_Eat_HasReachedApproach = 245,
        ActuatorVar_Eat_LastDistanceToTarget = 246,
        ActuatorVar_Flee_EscapeDestination = 247,
        ActuatorVar_ReserveSlot_ReservationRequested = 248,
        ActuatorVar_EquipFromInventory_ElapsedTime = 249,
        ActuatorVar_EquipFromInventory_SwitchApplied = 250,
        ActuatorVar_UnequipToInventory_ElapsedTime = 251,
        ActuatorVar_UnequipToInventory_SwitchApplied = 252,
        ActuatorVar_SwitchEquipment_ElapsedTime = 253,
        ActuatorVar_SwitchEquipment_SwitchApplied = 254,

        // --- 200–219: Canonical pooled fields (query-result-type dispatched) ---
        /// <summary>World position from closest/average item or agent, slot, workpost, notification, threat center, memory, etc.</summary>
        Position = 200,
        /// <summary>Scalar distance from spatial, slot, workpost, notification help-request, or memory queries.</summary>
        Distance = 201,
        /// <summary>Item or agent count from average sensed queries.</summary>
        MatchCount = 202,
        /// <summary>Threat scalar from radial, AOE, or thrust advertisement results.</summary>
        ThreatValue = 203,
        /// <summary>Stable 64-bit entity identity from spatial, slot, workpost, memory, or notification queries.</summary>
        EntityId = 204,
        /// <summary>Y-axis rotation in radians from schedule step, interaction slot facing, position query, etc.</summary>
        Rotation = 205,

        // --- 220+: Reserved ---
    }
    
    public enum BeliefCondition
    {
        GreaterOrEqual,
        LessOrEqual,
        GreaterThan,
        LessThan,
        Equal,
        NotEqual,
        InRange,
    }
}