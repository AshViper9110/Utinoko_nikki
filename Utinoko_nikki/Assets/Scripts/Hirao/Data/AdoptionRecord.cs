using System;

namespace AquaGarden.Data
{
    /// <summary>
    /// 里親に引き取られたペットの記録。
    /// </summary>
    [Serializable]
    public sealed class AdoptionRecord
    {
        public string instanceId;
        public string petTypeId;
        public string petName;
        public float finalGrowth;
        public double ageGameSeconds;
        public long createdUtcTicks;
        public long adoptedUtcTicks;
        public int serverPetId;

        public static AdoptionRecord From(PetInstanceData pet)
        {
            if (pet == null) throw new ArgumentNullException(nameof(pet));

            return new AdoptionRecord
            {
                instanceId = pet.instanceId,
                petTypeId = pet.petTypeId,
                petName = pet.petName,
                finalGrowth = pet.growth,
                ageGameSeconds = pet.ageGameSeconds,
                createdUtcTicks = pet.createdUtcTicks,
                serverPetId = pet.serverPetId,
                adoptedUtcTicks = DateTime.UtcNow.Ticks
            };
        }
    }
}
