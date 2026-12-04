using BannerlordExpanded.SpousesExpanded.Polygamy.Behaviors;
using HarmonyLib;
using System.Collections.Generic;
using System.Reflection;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.ViewModelCollection.Encyclopedia.Pages;

namespace BannerlordExpanded.SpousesExpanded.Polygamy.Patches
{
    [HarmonyPatchCategory("PolygamyModule")]
    [HarmonyPatch(typeof(EncyclopediaHeroPageVM), new[] { typeof(EncyclopediaPageArgs) })]
    [HarmonyPatch(MethodType.Constructor)]
    public static class EncyclopediaHeroPageVMPatch
    {
        [HarmonyPostfix]
        static void Postfix(EncyclopediaHeroPageVM __instance, EncyclopediaPageArgs args)
        {
            if (__instance == null || Hero.MainHero == null)
            {
                return;
            }

            FieldInfo heroField = AccessTools.Field(typeof(EncyclopediaHeroPageVM), "_hero");
            if (heroField?.GetValue(__instance) != Hero.MainHero)
            {
                return;
            }

            PlayerPolygamyBehavior registry = Campaign.Current?.GetCampaignBehavior<PlayerPolygamyBehavior>();
            if (registry == null)
            {
                return;
            }

            FieldInfo field = AccessTools.Field(typeof(EncyclopediaHeroPageVM), "_allRelatedHeroes");
            if (!(field?.GetValue(__instance) is List<Hero> allRelatedHeroes))
            {
                return;
            }

            bool added = false;
            foreach (Hero spouse in registry.GetAllSpouses())
            {
                if (spouse != null && !allRelatedHeroes.Contains(spouse))
                {
                    allRelatedHeroes.Add(spouse);
                    added = true;
                }
            }

            if (added)
            {
                field.SetValue(__instance, allRelatedHeroes);
                __instance.RefreshValues();
            }
        }
    }
}
