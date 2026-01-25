using UnityEngine;

namespace Soulcast.Combat.VFX
{
    public enum VFXType
    {
        Hit,
        Blast,
        Beam,
        Projectile,
        Buff
    }

    public enum VFXTriggerTiming
    {
        OnCast,
        OnImpact,
        OnHit,
        Continuous
    }
}
