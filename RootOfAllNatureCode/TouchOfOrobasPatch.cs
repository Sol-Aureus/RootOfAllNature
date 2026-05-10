using HarmonyLib;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Relics;
using RootOfAllNature.RootOfAllNatureCode.Relics;

namespace RootOfAllNature.RootOfAllNatureCode;

[HarmonyPatch(typeof(TouchOfOrobas), "get_RefinementUpgrades")]
public static class TouchOfOrobasPatch
{
    [HarmonyPostfix]
    public static void Postfix(Dictionary<ModelId, RelicModel> __result)
    {
        __result[ModelDb.Relic<GildedVine>().Id] = ModelDb.Relic<VinesOfGreed>();
    }
}