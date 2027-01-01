using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using UnityEngine;
using static CardStatistics;
using static UnityEngine.GraphicsBuffer;

namespace PathogensClan_MT2.Plugin
{
    public class CardEffectAdjustAttackByToxicity : CardEffectBase
    {
        private static CardStatistics.StatValueData? StatValueData { get; set; }

        public override PropDescriptions CreateEditorInspectorDescriptions()
        {
            return [];
        }

        public override bool TestEffect(CardEffectState cardEffectState, CardEffectParams cardEffectParams, ICoreGameManagers coreGameManagers)
        {
            if (StatValueData == null)
            {
                StatValueData = new()
                {
                    trackedValue = TrackedValues.Toxicity,
                };
            }
            var currentToxicity = coreGameManagers.GetCardStatistics().GetStatValue(StatValueData.Value);
            return currentToxicity >= 0 && cardEffectParams.targets.Count > 0;
        }

        public override IEnumerator ApplyEffect(CardEffectState cardEffectState, CardEffectParams cardEffectParams, ICoreGameManagers coreGameManagers, ISystemManagers sysManagers)
        {
            if (StatValueData == null)
            {
                StatValueData = new()
                {
                    trackedValue = TrackedValues.Toxicity,
                };
            }
            
            var currentToxicity = coreGameManagers.GetCardStatistics().GetStatValue(StatValueData.Value);

            foreach (var unit in cardEffectParams.targets)
            {
                CardUpgradeState cardUpgradeState = new();
                cardUpgradeState.Setup();
                cardUpgradeState.SetAttackDamage(currentToxicity);
                yield return unit.ApplyCardUpgrade(cardUpgradeState, onUpgradeFinished: delegate (CharacterState.UpgradeApplicationResult applicationResult)
                {
                    if (!coreGameManagers.GetSaveManager().PreviewMode)
                    {
                        CardEffectAddCardUpgradeToUnits.ShowTempUpgradeResultNotification(cardEffectState, coreGameManagers, sysManagers, applicationResult, cardUpgradeState, unit);
                    }
                }, isFromHiddenTrigger: cardEffectParams.isFromHiddenTrigger);
            }
        }
    }
}
