using System.Collections;
using System.Collections.Generic;
using TrainworksReloaded.Base;
using TrainworksReloaded.Base.Extensions;
using TrainworksReloaded.Core;
using TrainworksReloaded.Core.Interfaces;
using UnityEngine;

namespace PathogensClan_MT2.Plugin
//based off of RelicEffectPayCardCostWithPyreHealth
{
  public sealed class RelicEffectPayCardCostWithToxicity : RelicEffectBase, IPayCardCostWithoutEmberRelicEffect, IRelicEffect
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

    
    var container = Railend.GetContainer();
    var toxicityManager = container.GetInstance<ToxicityManager>();
    if (toxicityManager != null)
    {
      yield return toxicityManager.RewardToxicity(-num);
    }
	
		}
	}
}
}
