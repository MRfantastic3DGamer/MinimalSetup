using AI.AIRuntimeDataModels;
using Unity.Entities;

namespace Character
{
    public static class CharacterProfileBlobUtility
    {
        public static bool TryGet(
            in CharacterProfileBlobReference profileRef,
            out BlobAssetReference<CharacterProfileBlob> blob)
        {
            blob = profileRef.Blob;
            return blob.IsCreated;
        }

        public static ref readonly CharacterProfileBlob Get(in CharacterProfileBlobReference profileRef) =>
            ref profileRef.Blob.Value;

        public static bool TryGetPerception(
            in CharacterProfileBlobReference profileRef,
            out CharacterPerceptionData perception)
        {
            if (!TryGet(profileRef, out _))
            {
                perception = default;
                return false;
            }

            perception = profileRef.Blob.Value.CharacterPerception;
            return true;
        }

        public static int GetFaction(in CharacterProfileBlobReference profileRef) =>
            TryGet(profileRef, out _)
                ? profileRef.Blob.Value.CharacterPerception.Faction
                : 0;

        public static float GetPerceivedPower(in CharacterProfileBlobReference profileRef) =>
            TryGet(profileRef, out _)
                ? profileRef.Blob.Value.CharacterPerception.PerceivedPower
                : 0f;

        public static bool TryGetDefaultAction(
            in CharacterProfileBlobReference profileRef,
            out ActionData defaultAction)
        {
            if (!TryGet(profileRef, out _))
            {
                defaultAction = default;
                return false;
            }

            ref CharacterProfileBlob profile = ref profileRef.Blob.Value;
            if (!profile.HasDefaultAction)
            {
                defaultAction = default;
                return false;
            }

            defaultAction = profile.DefaultAction;
            return true;
        }
    }
}
