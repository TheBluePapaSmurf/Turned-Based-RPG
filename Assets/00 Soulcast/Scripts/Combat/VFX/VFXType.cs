using UnityEngine;

namespace Soulcast.Combat.VFX
{
    public enum VFXType
    {
        Hit,
        Blast,
        Beam,
        Projectile,
        Drain,
        Buff
    }

    public enum VFXTriggerTiming
    {
        OnCast,
        OnImpact,
        OnHit,
        Continuous,
        OneByOne
    }
}
