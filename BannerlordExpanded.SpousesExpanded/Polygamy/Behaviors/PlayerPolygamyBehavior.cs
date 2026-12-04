using BannerlordExpanded.SpousesExpanded.Utility;
using System.Collections.Generic;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Library;

namespace BannerlordExpanded.SpousesExpanded.Polygamy.Behaviors
{
    internal class PlayerPolygamyBehavior : CampaignBehaviorBase
    {
        Dictionary<Hero, MBList<Hero>> _secondarySpouses = new Dictionary<Hero, MBList<Hero>>(); // Key is which Main Hero, 

        public override void RegisterEvents()
        {
            CampaignEvents.OnGameLoadedEvent.AddNonSerializedListener(this, _ => Reconcile());
            CampaignEvents.OnNewGameCreatedEvent.AddNonSerializedListener(this, _ => Reconcile());
            CampaignEvents.DailyTickHeroEvent.AddNonSerializedListener(this, hero =>
            {
                if (hero == Hero.MainHero)
                {
                    Reconcile();
                }
            });
        }

        public override void SyncData(IDataStore dataStore)
        {
            dataStore.SyncData("BannerlordExpanded.SpousedExpanded_SecondarySpousesDictionary", ref _secondarySpouses);

            if (_secondarySpouses == null)
            {
                _secondarySpouses = new Dictionary<Hero, MBList<Hero>>();
            }
        }

        public bool IsSpouse(Hero hero)
        {
            if (hero == null || Hero.MainHero == null)
            {
                return false;
            }

            if (Hero.MainHero.Spouse == hero || hero.Spouse == Hero.MainHero)
            {
                return true;
            }

            MBList<Hero> spouses;
            return _secondarySpouses.TryGetValue(Hero.MainHero, out spouses) && spouses != null && spouses.Contains(hero);
        }

        public MBReadOnlyList<Hero> GetAllSpouses()
        {
            MBList<Hero> result = new MBList<Hero>();

            if (Hero.MainHero != null)
            {
                Hero primary = Hero.MainHero.Spouse;
                if (primary != null)
                {
                    result.Add(primary);
                }

                MBList<Hero> spouses;
                if (_secondarySpouses.TryGetValue(Hero.MainHero, out spouses) && spouses != null)
                {
                    foreach (Hero hero in spouses)
                    {
                        if (hero != null && !result.Contains(hero))
                        {
                            result.Add(hero);
                        }
                    }
                }
            }

            return new MBReadOnlyList<Hero>(result);
        }

        public MBList<Hero> GetPlayerSpouses()
        {
            return GetSecondarySpouses();
        }

        public void OnPlayerMarried(Hero newSpouse, Hero previousPrimary)
        {
            if (Hero.MainHero == null || newSpouse == null)
            {
                return;
            }

            MBList<Hero> spouses = GetSecondarySpouses();
            spouses.Remove(newSpouse);

            if (previousPrimary != null && previousPrimary.IsAlive && previousPrimary != newSpouse && !spouses.Contains(previousPrimary))
            {
                spouses.Add(previousPrimary);
            }

            SpousesExpandedUtil.RemoveExSpouse(Hero.MainHero, newSpouse);
            SpousesExpandedUtil.RemoveExSpouse(newSpouse, Hero.MainHero);

            if (previousPrimary != null)
            {
                SpousesExpandedUtil.RemoveExSpouse(Hero.MainHero, previousPrimary);
                SpousesExpandedUtil.RemoveExSpouse(previousPrimary, Hero.MainHero);
            }
        }

        public void OnPlayerSpouseDied(Hero victim, Hero primaryAtDeath)
        {
            if (Hero.MainHero == null || victim == null)
            {
                return;
            }

            MBList<Hero> spouses = GetSecondarySpouses();
            spouses.Remove(victim);

            SpousesExpandedUtil.RemoveExSpouse(Hero.MainHero, victim);
            SpousesExpandedUtil.RemoveExSpouse(victim, Hero.MainHero);

            if (primaryAtDeath == victim)
            {
                Hero promoted = null;
                foreach (Hero hero in spouses)
                {
                    if (hero != null && hero.IsAlive && hero != victim)
                    {
                        promoted = hero;
                        break;
                    }
                }

                if (promoted != null)
                {
                    spouses.Remove(promoted);
                    SpousesExpandedUtil.SetHeroSpouse(Hero.MainHero, promoted);
                    SpousesExpandedUtil.SetHeroSpouse(promoted, Hero.MainHero);
                    SpousesExpandedUtil.RemoveExSpouse(Hero.MainHero, promoted);
                    SpousesExpandedUtil.RemoveExSpouse(promoted, Hero.MainHero);
                }
            }
            else if (primaryAtDeath != null && primaryAtDeath.IsAlive && Hero.MainHero.Spouse != primaryAtDeath)
            {
                SpousesExpandedUtil.SetHeroSpouse(Hero.MainHero, primaryAtDeath);
                SpousesExpandedUtil.SetHeroSpouse(primaryAtDeath, Hero.MainHero);
                SpousesExpandedUtil.RemoveExSpouse(Hero.MainHero, primaryAtDeath);
                SpousesExpandedUtil.RemoveExSpouse(primaryAtDeath, Hero.MainHero);
                spouses.Remove(primaryAtDeath);
            }
        }

        public void SetPrimarySpouse(Hero hero)
        {
            if (hero == null || !IsSpouse(hero))
            {
                throw new System.Exception($"[BannerlordExpanded.SpousesExpanded]: Tried setting Hero {hero?.Name?.ToString() ?? "null"} as primary spouse even though he/she is not a spouse.");
            }

            if (Hero.MainHero.Spouse != hero)
            {
                MBList<Hero> spouses = GetSecondarySpouses();
                spouses.Remove(hero);

                Hero oldPrimary = Hero.MainHero.Spouse;
                if (oldPrimary != null && oldPrimary != hero && oldPrimary.IsAlive && !spouses.Contains(oldPrimary))
                {
                    spouses.Add(oldPrimary);
                }

                SpousesExpandedUtil.SetHeroSpouse(Hero.MainHero, hero);
                SpousesExpandedUtil.SetHeroSpouse(hero, Hero.MainHero);
            }
        }

        public void AddSpouse(Hero hero)
        {
            if (hero == null || Hero.MainHero == null || hero == Hero.MainHero.Spouse)
            {
                return;
            }

            MBList<Hero> spouses = GetSecondarySpouses();
            if (!spouses.Contains(hero))
            {
                spouses.Add(hero);
            }
        }

        public bool RemoveSpouse(Hero hero)
        {
            if (hero == null || Hero.MainHero == null)
            {
                return false;
            }

            MBList<Hero> spouses;
            _secondarySpouses.TryGetValue(Hero.MainHero, out spouses);

            if (Hero.MainHero.Spouse == hero)
            {
                Hero next = null;
                if (spouses != null)
                {
                    foreach (Hero secondary in spouses)
                    {
                        if (secondary != null && secondary.IsAlive)
                        {
                            next = secondary;
                            break;
                        }
                    }

                    if (next != null)
                    {
                        spouses.Remove(next);
                    }
                }

                if (next != null)
                {
                    SpousesExpandedUtil.SetHeroSpouse(Hero.MainHero, next);
                    SpousesExpandedUtil.SetHeroSpouse(next, Hero.MainHero);
                }
                else
                {
                    SpousesExpandedUtil.SetHeroSpouse(Hero.MainHero, null);
                }

                return true;
            }

            if (spouses != null && spouses.Remove(hero))
            {
                return true;
            }

            return false;
        }

        public void Reconcile()
        {
            if (Hero.MainHero == null)
            {
                return;
            }

            bool repaired = false;

            List<Hero> nullKeys = null;
            foreach (Hero key in _secondarySpouses.Keys)
            {
                if (key == null)
                {
                    if (nullKeys == null)
                    {
                        nullKeys = new List<Hero>();
                    }

                    nullKeys.Add(key);
                }
            }

            if (nullKeys != null)
            {
                foreach (Hero key in nullKeys)
                {
                    _secondarySpouses.Remove(key);
                }
            }

            MBList<Hero> playerSpouses;
            if (_secondarySpouses.TryGetValue(Hero.MainHero, out playerSpouses))
            {
                if (playerSpouses == null)
                {
                    playerSpouses = new MBList<Hero>();
                    _secondarySpouses[Hero.MainHero] = playerSpouses;
                }
                else
                {
                    MBList<Hero> cleaned = new MBList<Hero>();
                    foreach (Hero hero in playerSpouses)
                    {
                        if (hero == null || !hero.IsAlive || hero == Hero.MainHero || hero == Hero.MainHero.Spouse)
                        {
                            continue;
                        }

                        if (hero.Spouse != Hero.MainHero || cleaned.Contains(hero))
                        {
                            continue;
                        }

                        cleaned.Add(hero);
                    }

                    if (cleaned.Count != playerSpouses.Count)
                    {
                        playerSpouses.Clear();
                        foreach (Hero hero in cleaned)
                        {
                            playerSpouses.Add(hero);
                        }
                    }
                }
            }

            if (Hero.MainHero.Spouse != null && !Hero.MainHero.Spouse.IsAlive)
            {
                SpousesExpandedUtil.SetHeroSpouse(Hero.MainHero, null);
            }

            if (Hero.MainHero.Spouse == null && playerSpouses != null && playerSpouses.Count > 0)
            {
                Hero promoted = playerSpouses[0];
                playerSpouses.RemoveAt(0);
                SpousesExpandedUtil.SetHeroSpouse(Hero.MainHero, promoted);
                SpousesExpandedUtil.SetHeroSpouse(promoted, Hero.MainHero);
                repaired = true;
            }

            MBList<Hero> currentWives = new MBList<Hero>();
            if (Hero.MainHero.Spouse != null)
            {
                currentWives.Add(Hero.MainHero.Spouse);
            }

            if (playerSpouses != null)
            {
                foreach (Hero hero in playerSpouses)
                {
                    if (hero != null && !currentWives.Contains(hero))
                    {
                        currentWives.Add(hero);
                    }
                }
            }

            foreach (Hero wife in currentWives)
            {
                if (wife == null || !wife.IsAlive)
                {
                    continue;
                }

                if (SpousesExpandedUtil.RemoveExSpouse(Hero.MainHero, wife))
                {
                    repaired = true;
                }

                if (SpousesExpandedUtil.RemoveExSpouse(wife, Hero.MainHero))
                {
                    repaired = true;
                }
            }

            if (repaired)
            {
                InformationManager.DisplayMessage(new InformationMessage("[BE - Spouses Expanded] Repaired player spouse state."));
            }
        }

        MBList<Hero> GetSecondarySpouses()
        {
            if (Hero.MainHero == null)
            {
                return new MBList<Hero>();
            }

            MBList<Hero> spouses;
            if (!_secondarySpouses.TryGetValue(Hero.MainHero, out spouses) || spouses == null)
            {
                spouses = new MBList<Hero>();
                _secondarySpouses[Hero.MainHero] = spouses;
            }

            for (int i = spouses.Count - 1; i >= 0; i--)
            {
                Hero hero = spouses[i];
                if (hero == null || spouses.IndexOf(hero) != i)
                {
                    spouses.RemoveAt(i);
                }
            }

            return spouses;
        }
    }
}
