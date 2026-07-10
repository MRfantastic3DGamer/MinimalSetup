namespace Character
{
    /// <summary>
    /// Implemented by brain authoring on the same GameObject as movement authoring.
    /// Movement authoring skips movement-only blob baking when this marker is present.
    /// </summary>
    public interface ICharacterBrainBakeSource
    {
    }
}
