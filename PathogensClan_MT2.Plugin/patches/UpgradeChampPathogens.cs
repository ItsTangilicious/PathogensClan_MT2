using HarmonyLib;
using PathogensClan_MT2.Plugin;
using TrainworksReloaded.Core;
using TrainworksReloaded.Core.Interfaces;
﻿using BepInEx;
using BepInEx.Logging;
using ShinyShoe;

namespace PathogensClan_MT2.Plugin
{
    //Big thanks to GravitonGamer who made this Harmony patch for their upgrade champions mod!
    [HarmonyPatch(typeof(DeckScreen), "CollectCardsForMode")]
    public class PathogensAddChampionCardsToUpgradeList
    {
        public static void Postfix(SaveManager ___saveManager, DeckScreen.Mode ___mode, RelicEffectData ___relicEffectData, object ___cardUpgradesToApply, CardUpgradeMaskData ___cardUpgradeMaskData, List<CardState> __result,
             CardState ___forceExcludeCard, CardType ___cardTypeFilter, bool ___ignoreUpgradeLimit, GrantableRewardData.Source ___rewardSource, RelicManager ___relicManager, bool ___excludeFilteredOutCards, 
             DeckScreen.UpgradeType ___considerUpgradeType)
        {
            if (___relicManager.GetRelicEffects(new List<RelicEffectPathogensChampUpgrade>()).Count > 0)
            {
            
            if (___mode == DeckScreen.Mode.ApplyUpgrade || ___mode == DeckScreen.Mode.SpellMergeSelection )
            {
                Plugin.Logger.LogDebug($"Adding champion cards to upgrade list for mode: {___mode}...");

                // Get all champion cards in deck
                List<CardState> championCards = new List<CardState>(___saveManager.GetDeckState());
                championCards = [.. (from x in championCards
                                 where x.IsChampionCard()
                                 select x)];

                // No champion cards in deck, do nothing
                if (championCards.IsNullOrEmpty())
                {
                    Plugin.Logger.LogDebug("No champion cards found.");
                    return;
                }

                // Filter by relic effect
                if (___relicEffectData != null && ___mode != DeckScreen.Mode.SpellMergeSelection)
                {
                    Plugin.Logger.LogDebug($"Filtering by relic effect data...");
                    if (___relicEffectData.GetParamCardType() != CardType.Invalid)
                    {
                        championCards.RemoveAll((CardState c) => c.GetCardType() != ___relicEffectData.GetParamCardType());
                    }
                    if (!___relicEffectData.GetParamCharacterSubtype().IsNone)
                    {
                        for (int i = championCards.Count - 1; i >= 0; i--)
                        {
                            foreach (CardEffectState cardEffectState in championCards[i].GetEffectStates())
                            {
                                if (cardEffectState.GetCardEffect() is CardEffectSpawnMonster && !cardEffectState.GetParamCharacterData()!.GetSubtypes().Contains(___relicEffectData.GetParamCharacterSubtype()))
                                {
                                    championCards.RemoveAt(i);
                                }
                            }
                        }
                    }
                    if (___relicEffectData.GetUseIntRange())
                    {
                        championCards.RemoveAll((CardState c) => c.GetCostWithoutAnyModifications() < ___relicEffectData.GetParamMinInt() || c.GetCostWithoutAnyModifications() > ___relicEffectData.GetParamMaxInt());
                    }
                }

                // No champion cards in deck, do nothing
                if (championCards.IsNullOrEmpty())
                {
                    Plugin.Logger.LogDebug("No champion cards left after checking relic effect data.");
                    return;
                }


                // Get filters from upgrade data
                List<CardUpgradeMaskData> cardUpgradeMaskDatas = [];
                if (___cardUpgradesToApply != null)
                {
                    List<CardUpgradeData> upgradeDatas = (List<CardUpgradeData>)Traverse.Create(___cardUpgradesToApply).Field("UpgradeDatas").GetValue();
                    if (!upgradeDatas.IsNullOrEmpty())
                    {
                        foreach (CardUpgradeData upgradeData in upgradeDatas)
                        {
                            Plugin.Logger.LogDebug($"Found upgrade data: {upgradeData.Cheat_GetNameEnglish()} ({upgradeData.GetDebugName()}).");
                            cardUpgradeMaskDatas.AddRange(upgradeData.GetFilters());
                        }
                    }
                }

                // Get filter from deck screen
                if (___cardUpgradeMaskData != null)
                {
                    cardUpgradeMaskDatas.Add(___cardUpgradeMaskData);
                }

                // Log all the collected filters
                if (!cardUpgradeMaskDatas.IsNullOrEmpty())
                {
                    Plugin.Logger.LogDebug($"Found {cardUpgradeMaskDatas.Count} filter(s) to check :");
                    foreach (CardUpgradeMaskData cardUpgradeMaskData in cardUpgradeMaskDatas)
                    {
                        Plugin.Logger.LogDebug($"{cardUpgradeMaskData.name}");
                    }
                }

                // Validate each card and then add them to result if they passed
                foreach (CardState card in championCards)
                {
                    // Check if card is already in the upgrade list
                    if (__result.Contains(card))
                    {
                        Plugin.Logger.LogDebug($"Card {card.GetAssetName()} is already in the upgrade list, skipping.");
                        continue;
                    }

                    // Check if force exclued
                    if (___forceExcludeCard == card)
                    {
                        Plugin.Logger.LogDebug($"Card {card.GetAssetName()} is force excluded, skipping.");
                        continue;
                    }

                    // Check if card matches the card type filter
                    if (___cardTypeFilter != CardType.Invalid && card.GetCardType() != ___cardTypeFilter)
                    {
                        Plugin.Logger.LogDebug($"Card {card.GetAssetName()} does not match the card type filter {___cardTypeFilter}, skipping.");
                        continue;
                    }
                    card.CurrentDisabledReason = CardState.UpgradeDisabledReason.NONE;

                    // Check if card is eligible for upgrade based on upgrade slots
                    if (!___ignoreUpgradeLimit && ___rewardSource != GrantableRewardData.Source.Event && ___mode != DeckScreen.Mode.SpellMergeSelection)
                    {
                        using (GenericPools.GetList<IModifyCardUpgradeSlotCountRelicEffect>(out List<IModifyCardUpgradeSlotCountRelicEffect> relicEffects2))
                        {
                            int visibleUpgradeCount = card.GetVisibleUpgradeCount(___considerUpgradeType == DeckScreen.UpgradeType.Default, ___considerUpgradeType == DeckScreen.UpgradeType.RegionRun);
                            int maximumUpgradeCount;
                            if (___considerUpgradeType != DeckScreen.UpgradeType.Default)
                            {
                                maximumUpgradeCount = 1;
                            }
                            else
                            {
                                maximumUpgradeCount = ___saveManager.GetBalanceData().GetUpgradeSlots(card, (___relicManager != null) ? ___relicManager.GetRelicEffects<IModifyCardUpgradeSlotCountRelicEffect>(relicEffects2) : null, ___relicManager);
                            }
                            if (visibleUpgradeCount >= maximumUpgradeCount)
                            {
                                Plugin.Logger.LogDebug($"Card {card.GetAssetName()} has reached the maximum upgrade slots ({visibleUpgradeCount}/{maximumUpgradeCount}).");
                                if (!___excludeFilteredOutCards)
                                {
                                    card.CurrentDisabledReason = CardState.UpgradeDisabledReason.NoSlots;
                                    __result.Add(card);
                                }
                                continue;
                            }
                        }
                    }

                    // If there are no filters, add card to the result
                    if (cardUpgradeMaskDatas.IsNullOrEmpty())
                    {
                        __result.Add(card);
                        continue;
                    }

                    bool addCardToResult = true;
                    // Validate card for each filter
                    foreach (CardUpgradeMaskData cardUpgradeMaskData in cardUpgradeMaskDatas)
                    {
                        Plugin.Logger.LogDebug($"Checking upgrade eligibility for card {card.GetAssetName()} with filter {cardUpgradeMaskData.GetName()}.");

                        // Skip specific filters
                        if (cardUpgradeMaskData.GetName() == "OnlyUnitExcludingChamps")
                        {
                            continue;
                        }
                        else if (cardUpgradeMaskData.GetName() == "OnlyEquipment" || cardUpgradeMaskData.GetName() == "OnlySpells" || cardUpgradeMaskData.GetName() == "OnlyEquipment_EquipmentMerge")
                        {
                            addCardToResult = false;
                            break;
                        }

                        if (!cardUpgradeMaskData.FilterCard<CardState>(card, ___relicManager))
                        {
                            Plugin.Logger.LogDebug($"Card {card.GetAssetName()} is not eligible for upgrade due to reason: {cardUpgradeMaskData.GetUpgradeDisabledReason()}.");
                            if (___excludeFilteredOutCards)
                            {
                                addCardToResult = false;
                            }
                            else if (cardUpgradeMaskData.GetUpgradeDisabledReason() != CardState.UpgradeDisabledReason.NONE)
                            {
                                card.CurrentDisabledReason = cardUpgradeMaskData.GetUpgradeDisabledReason();
                            }
                            else
                            {
                                card.CurrentDisabledReason = CardState.UpgradeDisabledReason.NotEligible;
                            }
                            break;
                        }
                    }
                    if (addCardToResult)
                    {
                        __result.Add(card);
                    }
                }
            }
        }
    }
    }
}