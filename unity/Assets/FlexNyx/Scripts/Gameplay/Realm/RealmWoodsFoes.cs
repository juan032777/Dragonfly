using UnityEngine;

namespace FlexNyx.Gameplay.Realm
{
    /// <summary>Who lives in level 4's woods.</summary>
    public partial class RealmLevel
    {
        void ResetFoes() { }
        void ClearFoes() { }
        void StepFoes(float dt, float wasH) { }
        void BurnMoths() { }
        string FoeCall(WoodsMap.Thing t, ref int kind) => "";
    }
}
