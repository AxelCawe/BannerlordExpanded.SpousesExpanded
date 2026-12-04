using BannerlordExpanded.SpousesExpanded.Utility;
using HarmonyLib;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Conversation.Tags;

namespace BannerlordExpanded.SpousesExpanded.Polygamy.Patches
{
    [HarmonyPatchCategory("PolygamyModule")]
    [HarmonyPatch(typeof(PlayerIsSpouseTag), "IsApplicableTo")]
    public static class PlayerIsSpouseTagPatch
    {
        [HarmonyPostfix]
        static void Postfix(ref bool __result, CharacterObject character)
        {
            if (!__result && character != null && character.IsHero && character.HeroObject != null)
            {
                __result = SpousesExpandedUtil.IsPlayerSpouse(character.HeroObject);
            }
        }
    }
}
