using BannerlordExpanded.SpousesExpanded.Polygamy.Behaviors;
using HarmonyLib;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;

namespace BannerlordExpanded.SpousesExpanded.Polygamy.Patches
{
    [HarmonyPatchCategory("PolygamyModule")]
    [HarmonyPatch(typeof(KillCharacterAction), "ApplyInternal")]
    public static class KillCharacterActionPatch
    {
        internal readonly struct DeathContext
        {
            internal readonly Hero Victim;
            internal readonly Hero PrimaryAtDeath;
            internal readonly bool VictimWasPlayerSpouse;

            internal DeathContext(Hero victim, Hero primaryAtDeath, bool victimWasPlayerSpouse)
            {
                Victim = victim;
                PrimaryAtDeath = primaryAtDeath;
                VictimWasPlayerSpouse = victimWasPlayerSpouse;
            }
        }

        [HarmonyPrefix]
        static void Prefix(Hero victim, out DeathContext __state)
        {
            var mainHero = Hero.MainHero;
            var primary = mainHero?.Spouse;
            var registry = Campaign.Current?.GetCampaignBehavior<PlayerPolygamyBehavior>();
            bool wasSpouse = victim != null && mainHero != null && victim != mainHero && registry != null && registry.IsSpouse(victim);
            __state = new DeathContext(victim, primary, wasSpouse);
        }

        [HarmonyPostfix]
        static void Postfix(Hero victim, DeathContext __state)
        {
            if (!__state.VictimWasPlayerSpouse || victim == null || victim.IsAlive)
                return;

            var registry = Campaign.Current?.GetCampaignBehavior<PlayerPolygamyBehavior>();
            registry?.OnPlayerSpouseDied(victim, __state.PrimaryAtDeath);
        }
    }
}
