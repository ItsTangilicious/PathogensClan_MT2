using System.Collections;
using TrainworksReloaded.Base;
using TrainworksReloaded.Base.Extensions;
using TrainworksReloaded.Core;
using TrainworksReloaded.Core.Interfaces;
using UnityEngine;

namespace PathogensClan_MT2.Plugin
{
    public class CardEffectRewardToxicity : CardEffectBase
    {
        public override bool CanApplyInPreviewMode => true;
        private static CardStatistics.StatValueData? StatValueData { get; set; }

        public override PropDescriptions CreateEditorInspectorDescriptions()
        {
            PropDescriptions propDescriptions = new PropDescriptions();
            string fieldName = CardEffectFieldNames.ParamInt.GetFieldName();
            //string fieldName2 = CardEffectFieldNames.ParamBool.GetFieldName();
            propDescriptions[fieldName] = new PropDescription("Toxicity Amount", "", typeof(int), false);
            //propDescriptions[fieldName2] = new PropDescription("Toxicity is a Requirement");
            return propDescriptions;
        }
        public override bool TestEffect(CardEffectState cardEffectState, CardEffectParams cardEffectParams, ICoreGameManagers coreGameManagers)
        {
            var toxicityAmount = cardEffectState.GetParamInt();
            if (StatValueData == null)
            {
                StatValueData = new()
                {
                    trackedValue = TrackedValues.Toxicity,
                };
            }
            var currentToxicity = coreGameManagers.GetCardStatistics().GetStatValue(StatValueData.Value);
            return currentToxicity + toxicityAmount >= 0;
        }
        public override IEnumerator ApplyEffect(CardEffectState cardEffectState, CardEffectParams cardEffectParams, ICoreGameManagers coreGameManagers, ISystemManagers sysManagers)
        {
            var toxicityAmount = cardEffectState.GetParamInt();
            coreGameManagers.GetCardStatistics().IncrementStat(cardEffectParams.playedCard, TrackedValues.Toxicity, cardEffectState.GetParamInt());
            yield break;
        }
    }
}