using BannerlordExpanded.SpousesExpanded.Polygamy.Behaviors;
using HarmonyLib;
using System.Linq;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Conversation;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.Localization;

namespace BannerlordExpanded.SpousesExpanded.Polygamy.Patches
{
    [HarmonyPatchCategory("PolygamyModule")]
    [HarmonyPatch(typeof(ConversationHelper), "GetHeroRelationToHeroTextShort")]
    static class GetHeroRelationToHeroTextShortPatch
    {
        [HarmonyPostfix]
        static void Postfix(ref string __result, Hero queriedHero, Hero baseHero, bool uppercaseFirst)
        {
            var registry = Campaign.Current?.GetCampaignBehavior<PlayerPolygamyBehavior>();
            if (registry == null || Hero.MainHero == null || queriedHero == null || baseHero == null)
            {
                return;
            }

            TextObject textObject = null;

            if (baseHero == Hero.MainHero && registry.IsSpouse(queriedHero) || queriedHero == Hero.MainHero && registry.IsSpouse(baseHero))
            {
                textObject = GameTexts.FindText("str_spouse", null);
            }
            else if (baseHero == Hero.MainHero)
            {
                foreach (Hero spouse in registry.GetAllSpouses())
                {
                    if (spouse == null || !spouse.IsAlive)
                    {
                        continue;
                    }

                    if (spouse.Father == queriedHero)
                    {
                        textObject = GameTexts.FindText(!Hero.MainHero.IsFemale ? "str_wife_fatherinlaw" : "str_husband_fatherinlaw", null);
                        break;
                    }
                    else if (spouse.Mother == queriedHero)
                    {
                        textObject = GameTexts.FindText(Hero.MainHero.IsFemale ? "str_husband_motherinlaw" : "str_wife_motherinlaw", null);
                        break;
                    }
                    else if (spouse.Siblings.Contains(queriedHero))
                    {
                        textObject = GameTexts.FindText(Hero.MainHero.IsFemale ? (queriedHero.IsFemale ? "str_husband_sisterinlaw" : "str_husband_brotherinlaw") : (queriedHero.IsFemale ? "str_wife_sisterinlaw" : "str_wife_brotherinlaw"), null);
                        break;
                    }
                }
            }

            if (textObject != null)
            {
                string text = textObject.ToString();
                if (string.IsNullOrEmpty(text))
                {
                    return;
                }

                if (!char.IsLower(text[0]) != uppercaseFirst)
                {
                    char[] array = text.ToCharArray();
                    text = (uppercaseFirst ? array[0].ToString().ToUpper() : array[0].ToString().ToLower());
                    for (int i = 1; i < array.Length; i++)
                    {
                        text += array[i].ToString();
                    }
                }
                __result = text;
            }
        }
    }
}
