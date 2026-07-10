using System;
using System.Collections.Generic;

namespace AI.AIRuntimeDataModels
{
    /// <summary>
    ///     Represents an action that can be performed by an agent, with required and provided beliefs.
    /// </summary>
    public struct Actionable : IEquatable<Actionable>
    {
        public List<Belief> ProvidedBeliefs;
        public ActionData ActionData;
        public List<Belief> RequiredBeliefs;

        public float ConstCost;
        public UtilityAIQuery CostQuery;
        public UtilityAIResultField CostField;
        public float CostFieldMultiplier;

        public float ConstTime;
        public UtilityAIQuery TimeQuery;
        public UtilityAIResultField TimeField;
        public float TimeFieldMultiplier;

        public Actionable(List<Belief> providedBeliefs,
            ActionData actionData,
            List<Belief> requiredBeliefs,
            float constCost,
            UtilityAIResultField costField,
            float costFieldMultiplier,
            UtilityAIQuery costQuery,
            float constTime,
            UtilityAIResultField timeField,
            float timeFieldMultiplier,
            UtilityAIQuery timeQuery)
        {
            ProvidedBeliefs = providedBeliefs ?? new List<Belief>();
            ActionData = actionData;
            ConstCost = constCost;
            CostField = costField;
            CostFieldMultiplier = costFieldMultiplier;
            CostQuery = costQuery;
            ConstTime = constTime;
            TimeField = timeField;
            TimeFieldMultiplier = timeFieldMultiplier;
            TimeQuery = timeQuery;
            RequiredBeliefs = requiredBeliefs ?? new List<Belief>();
        }

        public bool Equals(Actionable other)
        {
            return Equals(ProvidedBeliefs,
                       other.ProvidedBeliefs) &&
                   ActionData.Equals(other.ActionData) &&
                   Equals(RequiredBeliefs,
                       other.RequiredBeliefs) &&
                   ConstCost.Equals(other.ConstCost) &&
                   CostQuery.Equals(other.CostQuery) &&
                   CostField == other.CostField &&
                   CostFieldMultiplier.Equals(other.CostFieldMultiplier) &&
                   ConstTime.Equals(other.ConstTime) &&
                   TimeQuery.Equals(other.TimeQuery) &&
                   TimeField == other.TimeField &&
                   TimeFieldMultiplier.Equals(other.TimeFieldMultiplier);
        }
    }
}
