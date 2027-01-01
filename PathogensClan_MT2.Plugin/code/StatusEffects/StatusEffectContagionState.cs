using ShinyShoe;
using System.Collections;

namespace PathogensClan_MT2.Plugin
{
    class StatusEffectContagionState : StatusEffectState
    {
        private CharacterState? associatedCharacter;

        public override bool TestTrigger(StatusEffectState.InputTriggerParams inputTriggerParams, OutputTriggerParams outputTriggerParams, ICoreGameManagers coreGameManagers)
        {
            this.associatedCharacter = null;
            if (inputTriggerParams.associatedCharacter != null && inputTriggerParams.associatedCharacter.IsAlive)
            {
                this.associatedCharacter = inputTriggerParams.associatedCharacter;
            }
            CharacterState? characterState = associatedCharacter;
            int stacks = ((characterState != null) ? characterState.GetStatusEffectStacks(GetStatusId()) : 0);
            return stacks > 0 && this.associatedCharacter != null;
        }

        protected override IEnumerator OnTriggered(StatusEffectState.InputTriggerParams inputTriggerParams, StatusEffectState.OutputTriggerParams outputTriggerParams, ICoreGameManagers coreGameManagers)
        {
            if (associatedCharacter == null || associatedCharacter.IsDead)
            {
                yield break;
            }

            CoreSignals.DamageAppliedPlaySound.Dispatch(Damage.Type.Poison);
            int numStacks = associatedCharacter.GetStatusEffectStacks(GetStatusId());
            int damageAmount = GetDamageAmount(numStacks);
            CharacterState? target = associatedCharacter;
            CombatManager combatManager = coreGameManagers.GetCombatManager();
            CombatManager.ApplyDamageToTargetParameters parameters = default(CombatManager.ApplyDamageToTargetParameters);
            parameters.damageType = Damage.Type.Poison;
            StatusEffectData sourceStatusEffectData = base.GetSourceStatusEffectData();
            parameters.affectedVfx = ((sourceStatusEffectData != null) ? sourceStatusEffectData.GetOnAffectedVFX() : null);
            parameters.relicState = inputTriggerParams.suppressingRelic;

            //Pray for me, trying to get this to also increase Toxicity
            //Holy crap, got it to work on try one :') 
            if (damageAmount >= associatedCharacter.GetHP() && combatManager != null)
            {
                yield return combatManager.ApplyDamageToTarget(damageAmount, target, parameters);
                coreGameManagers.GetCardStatistics().IncrementStat(null, TrackedValues.Toxicity, 1);
            }

            if (numStacks > 0)
            {
                //var list = new List<CharacterState>();
                // This line prevents the above list allocation.
                // Give other units on the floor this status effect.
                using (GenericPools.GetList<CharacterState>(out var list))
                {
                    RoomState? roomState = associatedCharacter.GetSpawnPoint()?.GetRoomOwner();
                    if (roomState != null)
                    {
                        roomState.AddCharactersToList(list, Team.Type.Heroes);
                        foreach (CharacterState characterState in list)
                        {
                            characterState.AddStatusEffect(GetStatusId(), 1);
                        }
                    }
                }
            }
        }

        public override int GetEffectMagnitude(int stacks = 1)
        {
            return GetDamageAmount(stacks);
        }

        private int GetDamageAmount(int stacks)
        {
            return (GetParamInt() + relicManager.GetModifiedStatusMagnitudePerStack(GetStatusId(), GetAssociatedCharacter().GetTeamType())) * stacks;
        }
    }
}