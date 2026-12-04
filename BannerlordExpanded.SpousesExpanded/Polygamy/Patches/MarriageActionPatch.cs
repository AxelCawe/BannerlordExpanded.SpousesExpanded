using BannerlordExpanded.SpousesExpanded.Polygamy.Behaviors;
using BannerlordExpanded.SpousesExpanded.Utility;
using HarmonyLib;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;

namespace BannerlordExpanded.SpousesExpanded.Polygamy.Patches
{
    [HarmonyPatchCategory("PolygamyModule")]
    [HarmonyPatch(typeof(MarriageAction), "ApplyInternal")]
    public static class MarriageActionPatch
    {
        [HarmonyPrefix]
        static void Prefix(Hero firstHero, Hero secondHero, out Hero __state)
        {
            __state = null;
            if (Hero.MainHero != null && (firstHero == Hero.MainHero || secondHero == Hero.MainHero))
            {
                __state = Hero.MainHero.Spouse;
                if (__state != null)
                {
                    SpousesExpandedUtil.SetHeroSpouse(Hero.MainHero, null);
                }
            }
        }

        [HarmonyPostfix]
        static void Postfix(Hero firstHero, Hero secondHero, Hero __state)
        {
            if (__state == null || Hero.MainHero == null)
                return;

            Hero other = firstHero == Hero.MainHero ? secondHero : firstHero;
            var registry = Campaign.Current?.GetCampaignBehavior<PlayerPolygamyBehavior>();
            if (Hero.MainHero.Spouse == other && registry != null)
            {
                registry.OnPlayerMarried(other, __state);
            }
            else
            {
                SpousesExpandedUtil.SetHeroSpouse(Hero.MainHero, __state);
            }
        }
    }
}
