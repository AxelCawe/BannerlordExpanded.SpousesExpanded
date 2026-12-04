using BannerlordExpanded.SpousesExpanded.BaseSpouseDialog.Behaviors;
using BannerlordExpanded.SpousesExpanded.Behaviors;
using BannerlordExpanded.SpousesExpanded.Divorce;
using BannerlordExpanded.SpousesExpanded.MarriageOfferForPlayer.Behaviors;
using BannerlordExpanded.SpousesExpanded.Polygamy.Behaviors;
using BannerlordExpanded.SpousesExpanded.Settings;
using HarmonyLib;
using System.Reflection;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Core;
using TaleWorlds.MountAndBlade;


namespace BannerlordExpanded.SpousesExpanded
{
    public class SubModule : MBSubModuleBase
    {
        bool harmonyPatched = false;
        protected override void OnSubModuleLoad()
        {
            base.OnSubModuleLoad();

        }

        protected override void OnSubModuleUnloaded()
        {
            base.OnSubModuleUnloaded();

        }

        protected override void OnBeforeInitialModuleScreenSetAsRoot()
        {
            base.OnBeforeInitialModuleScreenSetAsRoot();
            if (!harmonyPatched)
            {
                Harmony harmony = new Harmony("BannerlordExpanded.SpousesExpanded");
                var assembly = Assembly.GetExecutingAssembly();

                var settings = MCMSettings.Instance;
                if (settings != null)
                {
                    if (settings.PolygamyEnabled)
                        TryPatchCategory(harmony, assembly, "PolygamyModule");
                    if (settings.PregnancyAgeEnabled)
                        TryPatchCategory(harmony, assembly, "PregnancyAge");
                    if (settings.PregnancyDurationEnabled)
                        TryPatchCategory(harmony, assembly, "PregnancyDuration");
                    if (settings.CustomFemaleOffSpringEnabled)
                        TryPatchCategory(harmony, assembly, "FemaleOffSpring");
                    if (settings.CustomMortalityInLaborEnabled)
                        TryPatchCategory(harmony, assembly, "MaternalMortalityInLabor");
                    if (settings.CustomStillBirthEnabled)
                        TryPatchCategory(harmony, assembly, "StillBirth");
                    if (settings.CustomTwinProbabilityEnabled)
                        TryPatchCategory(harmony, assembly, "TwinProbability");
                    if (settings.PregnancyChanceEnabled)
                        TryPatchCategory(harmony, assembly, "PregnancyChance");
                }

                try
                {
                    harmony.PatchAllUncategorized(assembly);
                }
                catch (System.Exception ex)
                {
                    TaleWorlds.Library.Debug.Print($"[BannerlordExpanded.SpousesExpanded] Failed to patch uncategorized methods: {ex}");
                }
                //harmony.PatchAll(Assembly.GetExecutingAssembly());

                harmonyPatched = true;
            }
        }

        protected override void OnGameStart(Game game, IGameStarter gameStarter)
        {
            base.OnGameStart(game, gameStarter);
            if (gameStarter is CampaignGameStarter)
                AddBehaviors(gameStarter as CampaignGameStarter);
        }

        private void AddBehaviors(CampaignGameStarter gameStarter)
        {
            var settings = MCMSettings.Instance;
            if (settings == null) return;

            gameStarter.AddBehavior(new BaseWifeDialogBehavior());

            if (settings.PolygamyEnabled)
            {
                gameStarter.AddBehavior(new PlayerPolygamyBehavior());
                gameStarter.AddBehavior(new PlayerPolygamySetMainSpouseBehavior());
            }
            if (settings.DontWantEldestMemberEnabled)
            {
                gameStarter.AddBehavior(new DontWantEldestMemberBehavior());
            }
            if (settings.MarriageOfferForPlayerEnabled)
            {
                gameStarter.AddBehavior(new MarriageOfferForPlayerBehavior());
            }
            if (settings.DivorceEnabled)
            {
                gameStarter.AddBehavior(new PlayerDivorceBehavior());
            }

        }

        private static void TryPatchCategory(Harmony harmony, Assembly assembly, string category)
        {
            try
            {
                harmony.PatchCategory(assembly, category);
            }
            catch (System.Exception ex)
            {
                TaleWorlds.Library.Debug.Print($"[BannerlordExpanded.SpousesExpanded] Failed to patch category '{category}': {ex}");
            }
        }
    }
}