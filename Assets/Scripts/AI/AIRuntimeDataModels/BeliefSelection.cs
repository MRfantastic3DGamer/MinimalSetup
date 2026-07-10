using System;

namespace AI.AIRuntimeDataModels
{
    public readonly struct BeliefSelection : IEquatable<BeliefSelection>
    {
        public readonly Belief Belief;
        public readonly Considerable[] Considerable;
        public readonly ConsiderationFunctionData[] Functions;

        public BeliefSelection(Belief belief, Considerable[] considerable, ConsiderationFunctionData[] functions)
        {
            Belief = belief;
            Considerable = considerable;
            Functions = functions;
        }

        public bool Equals(BeliefSelection other)
        {
            return Belief.Equals(other.Belief) && Equals(Considerable, other.Considerable) && Equals(Functions, other.Functions);
        }

        public override bool Equals(object obj)
        {
            return obj is BeliefSelection other && Equals(other);
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(Belief, Considerable, Functions);
        }

        public static bool operator ==(BeliefSelection left, BeliefSelection right) => left.Equals(right);
        public static bool operator !=(BeliefSelection left, BeliefSelection right) => !left.Equals(right);
    }
}