using System;

namespace AI.AIRuntimeDataModels
{
    /// <summary>
    /// Key for an action. The corresponding action handler on the agent executes the behavior.
    /// </summary>
    /// <remarks>
    /// <see cref="Variant"/> is the action id (for example catalog index) used to key actuators and distinguish actionables.
    /// </remarks>
    public struct ActionData : IEquatable<ActionData>
    {

        public int Variant;

        public ActionData(int variant)
        {
            Variant = variant;
        }
        
        public static bool operator ==(ActionData left, ActionData right) => left.Equals(right);
        public static bool operator !=(ActionData left, ActionData right) => !left.Equals(right);
        public bool Equals(ActionData other) => Variant == other.Variant;
        public override int GetHashCode() => Variant;
        public override bool Equals(object obj) => obj is ActionData other && Equals(other);
    }

    [Flags]
    public enum ActionType : uint
    {
        None = 0,

        MoveTowards = 1 << 0,
        LookTowards = 1 << 1,
        MoveAwayFrom = 1 << 2,
        HideFrom = 1 << 3,
        Movement = MoveTowards | LookTowards | MoveAwayFrom | HideFrom,

        Interact = 1 << 14,
        Destroy = 1 << 15,
        Throw = 1 << 16,
        Mount = 1 << 17,
        Carry = 1 << 18,
        Rotate = 1 << 19,
        AttackMelee = 1 << 20,
        AttackRanged = 1 << 21,
        Block = 1 << 22,
        Dodge = 1 << 23,
        Pickup = 1 << 24,

        Interaction = Interact | Destroy | Throw | Mount | Carry | Rotate | AttackMelee | AttackRanged | Block | Dodge |
                      Pickup,

        Action = Movement | Interaction,


        ShowHappiness = 1 << 6,
        ShowAnger = 1 << 7,
        ShowDisgust = 1 << 8,
        ShowAwe = 1 << 9,
        ShowFear = 1 << 10,
        ShowSadness = 1 << 11,
        ShowSurprise = 1 << 12,
        Emotions = ShowHappiness | ShowAnger | ShowDisgust | ShowAwe | ShowFear | ShowSadness | ShowSurprise,

        Quickly = 1 << 13,

        Forward = 1 << 27,
        Backword = 1 << 28,
        LHanded = 1 << 29,
        RHanded = 1 << 30,
        AntyClockwise = LHanded,
        Clockwise = RHanded,
        Direction = Forward | Backword | LHanded | RHanded
    }
}