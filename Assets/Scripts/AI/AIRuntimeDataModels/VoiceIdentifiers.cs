using System;
using System.Runtime.CompilerServices;
using AI.Schedule;

namespace AI.Voice
{
    /// <summary>Baked hash id for a designer-defined event type string (e.g. proximity.enter).</summary>
    public struct EventTypeId : IEquatable<EventTypeId>
    {
        public uint Value;

        public static EventTypeId FromString(string eventTypeName)
        {
            return new EventTypeId { Value = NameStringHasher.Compute(eventTypeName) };
        }

        public bool Equals(EventTypeId other) => Value == other.Value;
        public override bool Equals(object obj) => obj is EventTypeId other && Equals(other);
        public override int GetHashCode() => (int)Value;

        public static bool operator ==(EventTypeId left, EventTypeId right) => left.Value == right.Value;
        public static bool operator !=(EventTypeId left, EventTypeId right) => left.Value != right.Value;
    }

    /// <summary>Baked hash id for a designer-defined voice action asset.</summary>
    public struct VoiceActionId : IEquatable<VoiceActionId>
    {
        public uint Value;

        public static VoiceActionId FromString(string actionId)
        {
            return new VoiceActionId { Value = NameStringHasher.Compute(actionId) };
        }

        public bool Equals(VoiceActionId other) => Value == other.Value;
        public override bool Equals(object obj) => obj is VoiceActionId other && Equals(other);
        public override int GetHashCode() => (int)Value;

        public static bool operator ==(VoiceActionId left, VoiceActionId right) => left.Value == right.Value;
        public static bool operator !=(VoiceActionId left, VoiceActionId right) => left.Value != right.Value;
    }
}
