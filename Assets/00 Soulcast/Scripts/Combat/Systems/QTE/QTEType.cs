using UnityEngine;

namespace Soulcast.Combat.QTE
{
    public enum QTEType
    {
        None,
        Tapping,
        Swiping,
        Drawing,
        Shouting,
        Smashing
    }

    public enum QTEResult
    {
        Success,
        Fail,
        Timeout
    }
}
