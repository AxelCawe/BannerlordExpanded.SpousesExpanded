using BannerlordExpanded.SpousesExpanded.Polygamy.Behaviors;
using HarmonyLib;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.CampaignBehaviors;

namespace BannerlordExpanded.SpousesExpanded.Polygamy.Patches
{
    internal static class PolygamyMarriageEligibility
    {
        internal static bool Evaluate(bool vanillaResult)
        {
            Hero target = Hero.OneToOneConversationHero;
            var registry = Campaign.Current?.GetCampaignBehavior<PlayerPolygamyBehavior>();
            if (registry == null)
                return vanillaResult;

            if (vanillaResult)
                return !registry.IsSpouse(target);

            return target != null
                && Hero.MainHero != null
                && target.IsAlive
                && !target.IsPrisoner
                && !registry.IsSpouse(target)
                && target.IsFemale != Hero.MainHero.IsFemale
                && !FactionManager.IsAtWarAgainstFaction(Hero.MainHero.MapFaction, target.MapFaction);
        }
    }

    [HarmonyPatchCategory("PolygamyModule")]
    [HarmonyPatch(typeof(RomanceCampaignBehavior), "conversation_player_eligible_for_marriage_with_hero_rltv_on_condition")]
    public static class ConversationPlayerElligibleForMarriagePatch
    {
        [HarmonyPostfix]
        static void Postfix(ref bool __result)
        {
            __result = PolygamyMarriageEligibility.Evaluate(__result);
        }
    }
}
