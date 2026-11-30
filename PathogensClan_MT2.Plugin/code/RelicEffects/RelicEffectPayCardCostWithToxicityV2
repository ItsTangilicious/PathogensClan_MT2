using System.Collections;
using System.Collections.Generic;
using TrainworksReloaded.Base;
using TrainworksReloaded.Base.Extensions;
using TrainworksReloaded.Core;
using TrainworksReloaded.Core.Interfaces;
using UnityEngine;

namespace PathogensClan_MT2.Plugin
//based off of RelicEffectPayCardCostWithPyreHealth
//review relic effects that change other HUDs for help, this isn't changing Toxicity amount when used as of Nov 29th
{
  public sealed class RelicEffectPayCardCostWithToxicityV2 : RelicEffectBase, IPayCardCostWithoutEmberRelicEffect, IRelicEffect
{
	private int healthCostScale;

	public override PropDescriptions CreateEditorInspectorDescriptions()
	{
		return new PropDescriptions { [RelicEffectFieldNames.ParamInt.GetFieldName()] = new PropDescription("Health for Energy Cost Scale", "e.g. Scale=3 means if it costs 1 Ember, it takes 3 Pyre Health") };
	}

	public override void Initialize(RelicState relicState, RelicData relicData, RelicEffectData relicEffectData)
	{
		base.Initialize(relicState, relicData, relicEffectData);
		healthCostScale = relicEffectData.GetParamInt();
	}

	public bool TestRelicEffectPayCardCostWithoutEmber(CardState cardToPlay, RoomState? roomState, bool isCurrentlyAffordable, RelicEffectParams relicEffectParams, ICoreGameManagers coreGameManagers)
	{
		if (healthCostScale <= 0)
		{
		  return false;
		}
		if (isCurrentlyAffordable)
		{
			return false;
		}
		if (cardToPlay.IsConsumeRemainingEnergyCostType())
		{
			return false;
		}
		var container = Railend.GetContainer();
		var toxicityManager = container.GetInstance<ToxicityManager>();
		CardStatistics cardStatistics = coreGameManagers.GetCardStatistics();
		MonsterManager monsterManager = coreGameManagers.GetMonsterManager();
		RelicManager relicManager = coreGameManagers.GetRelicManager();
		int cost = cardToPlay.GetCost(cardStatistics, monsterManager, relicManager, roomState);
		int num = healthCostScale * cost;
		if (num > toxicityManager.GetCurrentToxicity())
			{
				return false;
			}
		return true;
	}

	public void ApplyRelicEffectPayCardCostWithoutEmber(CardState cardToPlay, RoomState? roomState, bool isCurrentlyAffordable, RelicEffectParams relicEffectParams, ICoreGameManagers coreGameManagers)
	{
		CardStatistics cardStatistics = coreGameManagers.GetCardStatistics();
		MonsterManager monsterManager = coreGameManagers.GetMonsterManager();
		RelicManager relicManager = coreGameManagers.GetRelicManager();
		PlayerManager playerManager = coreGameManagers.GetPlayerManager();
		int cost = cardToPlay.GetCost(cardStatistics, monsterManager, relicManager, roomState);
		int num = healthCostScale * cost;
		
	}
	public bool TestEffect(CardState cardToPlay, RoomState? roomState, CardEffectState cardEffectState, CardEffectParams cardEffectParams, ICoreGameManagers coreGameManagers)
        {
        var container = Railend.GetContainer();
        var toxicityManager = container.GetInstance<ToxicityManager>();
		CardStatistics cardStatistics = coreGameManagers.GetCardStatistics();
		MonsterManager monsterManager = coreGameManagers.GetMonsterManager();
		RelicManager relicManager = coreGameManagers.GetRelicManager();
		int cost = cardToPlay.GetCost(cardStatistics, monsterManager, relicManager, roomState);
		int num = healthCostScale * cost;
            if (toxicityManager == null)
            {
                return false;
            }
            var toxicityAmount = cardEffectState.GetParamInt();
            return toxicityManager.GetCurrentToxicity() + num >= 0;
        }
	 public IEnumerator ApplyEffect(CardState cardToPlay, RoomState? roomState, bool isCurrentlyAffordable, RelicEffectParams relicEffectParams, ICoreGameManagers coreGameManagers)
		{
		var container = Railend.GetContainer();
		var toxicityManager = container.GetInstance<ToxicityManager>();
		CardStatistics cardStatistics = coreGameManagers.GetCardStatistics();
		MonsterManager monsterManager = coreGameManagers.GetMonsterManager();
		RelicManager relicManager = coreGameManagers.GetRelicManager();
		int cost = cardToPlay.GetCost(cardStatistics, monsterManager, relicManager, roomState);
		int num = healthCostScale * cost;
		var saveManager = coreGameManagers.GetSaveManager();
            if(saveManager.PreviewMode)
            {
                yield break;
            }
		  if (toxicityManager != null)
            {
                yield return toxicityManager.RewardToxicity(num);
            }
            
            yield break;
		}
	}
}
