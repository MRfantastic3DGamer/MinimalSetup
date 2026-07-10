using System;

namespace AI.AIRuntimeDataModels
{
    [Flags]
    public enum CharacterFactionTag : uint
    {
        None = 0,
        // 2 bits for describing diet
        Herbivore = 1 << 0,
        Carnivore = 1 << 1,
        Omnivore = Herbivore | Carnivore,
        
        // 2 bits for describing size
        Size1 = 1 << 2,   // 01xx
        Size2 = 2 << 2,   // 10xx  
        Size3 = 3 << 2,   // 11xx

        SizeMask = 3 << 2,
        
        // rest of the bits follows...
    }
}