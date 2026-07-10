using Unity.Entities;

namespace Character.ModularStates
{
    public struct CrouchStateConfig : IComponentData
    {
        public float CrouchSpeed;
        public float CrouchHeight;
        public float StandHeight;
    }

    public struct CrouchStateVariables : IComponentData
    {
        public float CurrentCrouchAmount;
    }
}
