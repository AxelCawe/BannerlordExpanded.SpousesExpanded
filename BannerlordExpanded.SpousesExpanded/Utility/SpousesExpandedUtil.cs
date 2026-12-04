using BannerlordExpanded.SpousesExpanded.Polygamy.Behaviors;
using BannerlordExpanded.SpousesExpanded.Settings;
using System.Reflection;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.Library;

namespace BannerlordExpanded.SpousesExpanded.Utility
{
    public static class SpousesExpandedUtil
    {
        private static readonly FieldInfo SpouseField = typeof(Hero).GetField("_spouse", BindingFlags.Instance | BindingFlags.NonPublic);
        private static readonly FieldInfo ExSpousesField = typeof(Hero).GetField("_exSpouses", BindingFlags.Instance | BindingFlags.NonPublic);

        public static bool IsPlayerSpouse(Hero hero)
        {
            if (hero == null || Hero.MainHero == null)
                return false;

            if (MCMSettings.Instance != null && MCMSettings.Instance.PolygamyEnabled)
            {
                var registry = Campaign.Current?.GetCampaignBehavior<PlayerPolygamyBehavior>();
                if (registry != null)
                    return registry.IsSpouse(hero);
            }

            return Hero.MainHero.Spouse == hero;
        }

        public static bool IsPlayerMarried()
        {
            if (MCMSettings.Instance != null && MCMSettings.Instance.PolygamyEnabled)
                return false;

            return Hero.MainHero?.Spouse != null;
        }

        public static bool DivorceHero(Hero hero)
        {
            if (hero == null || Hero.MainHero == null)
                return false;

            InformationManager.DisplayMessage(new InformationMessage("[BE - Spouses Expanded] DivorceHero called for " + hero.Name.ToString()));
            bool success = false;

            if (MCMSettings.Instance != null && MCMSettings.Instance.PolygamyEnabled)
            {
                var registry = Campaign.Current?.GetCampaignBehavior<PlayerPolygamyBehavior>();
                if (registry != null)
                {
                    success = registry.RemoveSpouse(hero);
                }
                else if (hero == Hero.MainHero.Spouse)
                {
                    SetHeroSpouse(Hero.MainHero, null);
                    success = true;
                }
            }
            else if (hero == Hero.MainHero.Spouse)
            {
                SetHeroSpouse(Hero.MainHero, null);
                success = true;
            }

            if (success)
            {
                SetHeroSpouse(hero, null);
                AddExSpouse(Hero.MainHero, hero);
                AddExSpouse(hero, Hero.MainHero);
                ChangeRomanticStateAction.Apply(Hero.MainHero, hero, Romance.RomanceLevelEnum.Ended);
            }

            return success;
        }

        public static void SetHeroSpouse(Hero mainHero, Hero spouse)
        {
            if (mainHero == null || SpouseField == null)
                return;

            SpouseField.SetValue(mainHero, spouse);
        }

        public static bool RemoveExSpouse(Hero hero, Hero exSpouse)
        {
            if (hero == null || exSpouse == null || ExSpousesField == null)
                return false;

            var list = ExSpousesField.GetValue(hero) as MBList<Hero>;
            return list != null && list.Remove(exSpouse);
        }

        public static void AddExSpouse(Hero hero, Hero exSpouse)
        {
            if (hero == null || exSpouse == null || ExSpousesField == null)
                return;

            var list = ExSpousesField.GetValue(hero) as MBList<Hero>;
            if (list != null && !list.Contains(exSpouse))
                list.Add(exSpouse);
        }
    }
}
