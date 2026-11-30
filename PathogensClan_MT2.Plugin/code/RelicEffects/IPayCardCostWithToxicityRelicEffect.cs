using System.Collections;
using System.Collections.Generic;
using System.Text;

namespace PathogensClan_MT2.Plugin
{
public interface IPayCardCostWithToxicityRelicEffect : IRelicEffect, IOverridesEditorInspectorDescriptions
{
	bool TestRelicEffectPayCardCostWithoutEmber(CardState cardToPlay, RoomState? roomState, bool isCurrentlyAffordable, RelicEffectParams relicEffectParams, ICoreGameManagers coreGameManagers);

	public virtual IEnumerator ApplyRelicEffectPayCardCostWithoutEmber(CardState cardToPlay, RoomState? roomState, bool isCurrentlyAffordable, RelicEffectParams relicEffectParams, ICoreGameManagers coreGameManagers)
  {
		yield break;
	}
}
}
