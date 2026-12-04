using BannerlordExpanded.SpousesExpanded.Polygamy.Behaviors;
using HarmonyLib;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.GameComponents;

namespace BannerlordExpanded.SpousesExpanded.Polygamy.Patches
{
    [HarmonyPatchCategory("PolygamyModule")]
    [HarmonyPatch(typeof(DefaultMarriageModel), "IsSuitableForMarriage")]
    public static class IsSuitableForMarriagePatch
    {
        [HarmonyPostfix]
        static void Postfix(ref bool __result, Hero maidenOrSuitor)
        {
            if (maidenOrSuitor == null) return;

            var registry = Campaign.Current?.GetCampaignBehavior<PlayerPolygamyBehavior>();
            if (registry == null) return;

            if (!__result && maidenOrSuitor == Hero.MainHero && maidenOrSuitor.IsActive) __result = true;

            if (__result && registry.IsSpouse(maidenOrSuitor)) __result = false;
        }
    }
}
