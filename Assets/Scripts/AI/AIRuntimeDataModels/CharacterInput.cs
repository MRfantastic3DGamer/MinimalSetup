using Unity.Entities;
using Unity.Mathematics;

namespace Character
{
    public struct CharacterInput : IComponentData
    {
        public float3 Movement;
        public float3 LookDirection;
        
        public bool Sprint;
        public bool Jump;
        public bool Crouch;
        
        public bool LightAttackTrigger;
        public bool HeavyAttackTrigger;
        public bool ThrowAttackTrigger;
        public bool Interact1Trigger;
        public bool Interact2Trigger;
        public bool Interact3Trigger;
        public bool Interact4Trigger;

        /// <summary>Held while beast sense is active. Wire from the input system separately.</summary>
        public bool BeastSenseHeld;
    }
}