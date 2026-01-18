using UnityEngine;

namespace Soulcast.Audio
{
    public enum SurfaceType
    {
        Stone,
        Grass,
        Gravel,
        Metal,
        Rug,
        Sand,
        Snow,
        WaterOrMud,
        Wood
    }

    public enum FootstepIntensity
    {
        Soft,
        Medium,
        Hard
    }

    public enum FootstepVariant
    {
        A,
        B,
        C,
        D,
        E
    }

    public enum FootstepStyle
    {
        Bare,
        Shoe
    }

    [CreateAssetMenu(fileName = "New Surface Type Data", menuName = "Soulcast/Audio/Surface Type Data")]
    public class SurfaceTypeData : ScriptableObject
    {
        [System.Serializable]
        public class FootstepClipSet
        {
            [Header("Walking Clips")]
            public AudioClip[] softClips = new AudioClip[5];
            public AudioClip[] mediumClips = new AudioClip[5];
            public AudioClip[] hardClips = new AudioClip[5];

            [Header("Special Clips")]
            public AudioClip[] jumpClips = new AudioClip[2];
            public AudioClip[] landClips = new AudioClip[2];
            public AudioClip[] scuffClips = new AudioClip[2];
        }

        [Header("Surface Info")]
        public SurfaceType surfaceType;
        public PhysicsMaterial physicMaterial;

        [Header("Footstep Clips")]
        public FootstepClipSet bareFootClips;
        public FootstepClipSet shoeClips;

        public AudioClip GetFootstepClip(FootstepStyle style, FootstepIntensity intensity, FootstepVariant variant)
        {
            FootstepClipSet clipSet = style == FootstepStyle.Bare ? bareFootClips : shoeClips;
            AudioClip[] clips = intensity switch
            {
                FootstepIntensity.Soft => clipSet.softClips,
                FootstepIntensity.Medium => clipSet.mediumClips,
                FootstepIntensity.Hard => clipSet.hardClips,
                _ => clipSet.mediumClips
            };

            int index = (int)variant;
            if (index >= 0 && index < clips.Length && clips[index] != null)
            {
                return clips[index];
            }

            return null;
        }

        public AudioClip GetRandomFootstepClip(FootstepStyle style, FootstepIntensity intensity)
        {
            FootstepClipSet clipSet = style == FootstepStyle.Bare ? bareFootClips : shoeClips;
            AudioClip[] clips = intensity switch
            {
                FootstepIntensity.Soft => clipSet.softClips,
                FootstepIntensity.Medium => clipSet.mediumClips,
                FootstepIntensity.Hard => clipSet.hardClips,
                _ => clipSet.mediumClips
            };

            AudioClip[] validClips = System.Array.FindAll(clips, clip => clip != null);
            if (validClips.Length > 0)
            {
                return validClips[Random.Range(0, validClips.Length)];
            }

            return null;
        }

        public AudioClip GetRandomJumpClip(FootstepStyle style)
        {
            FootstepClipSet clipSet = style == FootstepStyle.Bare ? bareFootClips : shoeClips;
            AudioClip[] validClips = System.Array.FindAll(clipSet.jumpClips, clip => clip != null);
            return validClips.Length > 0 ? validClips[Random.Range(0, validClips.Length)] : null;
        }

        public AudioClip GetRandomLandClip(FootstepStyle style)
        {
            FootstepClipSet clipSet = style == FootstepStyle.Bare ? bareFootClips : shoeClips;
            AudioClip[] validClips = System.Array.FindAll(clipSet.landClips, clip => clip != null);
            return validClips.Length > 0 ? validClips[Random.Range(0, validClips.Length)] : null;
        }

        public AudioClip GetRandomScuffClip(FootstepStyle style)
        {
            FootstepClipSet clipSet = style == FootstepStyle.Bare ? bareFootClips : shoeClips;
            AudioClip[] validClips = System.Array.FindAll(clipSet.scuffClips, clip => clip != null);
            return validClips.Length > 0 ? validClips[Random.Range(0, validClips.Length)] : null;
        }
    }
}
