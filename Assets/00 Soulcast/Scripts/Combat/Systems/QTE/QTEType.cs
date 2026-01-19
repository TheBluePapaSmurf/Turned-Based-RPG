using UnityEngine;

namespace Soulcast.Combat.QTE
{
    public enum QTEType
    {
        None,
        Tapping,
        Swiping,
        Drawing,
        Shouting
    }

    public enum QTEResult
    {
        Success,
        Fail,
        Timeout
    }
}
