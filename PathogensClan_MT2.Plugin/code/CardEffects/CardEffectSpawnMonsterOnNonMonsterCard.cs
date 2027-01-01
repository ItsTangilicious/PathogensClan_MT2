using System.Collections;
using TrainworksReloaded.Base;
using TrainworksReloaded.Base.Extensions;
using TrainworksReloaded.Core;
using TrainworksReloaded.Core.Interfaces;
using UnityEngine;
using ShinyShoe;

//thanks Brandon for this effect! 
namespace PathogensClan_MT2.Plugin
{
    public sealed class CardEffectSpawnMonsterOnNonMonsterCard : CardEffectBase
    {
        public override bool CanApplyInPreviewMode => false;

        public override PropDescriptions CreateEditorInspectorDescriptions()
        {
            return new PropDescriptions { [CardEffectFieldNames.ParamCharacterData.GetFieldName()] = new PropDescription("Monster To Spawn") };
        }

        public override bool TestEffect(CardEffectState cardEffectState, CardEffectParams cardEffectParams, ICoreGameManagers coreGameManagers)
        {
            RoomState? selectedRoom = cardEffectParams.GetSelectedRoom(coreGameManagers.GetRoomManager());
            if (selectedRoom == null || selectedRoom.GetIsPyreRoom())
            {
                return false;
            }
            int characterSize = cardEffectParams.playedCard?.GetSize() ?? cardEffectState.GetParamCharacterData()?.GetSize() ?? 1;
            return coreGameManagers.GetMonsterManager().GetCanSpawnMonster(cardEffectParams.selectedRoom, cardEffectParams.dropLocation, characterSize, ignoreCapacity: true);
        }

        public override IEnumerator ApplyEffect(CardEffectState cardEffectState, CardEffectParams cardEffectParams, ICoreGameManagers coreGameManagers, ISystemManagers sysManagers)
        {
            MonsterManager monsterManager = coreGameManagers.GetMonsterManager();
            RoomManager roomManager = coreGameManagers.GetRoomManager();
            CombatManager combatManager = coreGameManagers.GetCombatManager();
            SaveManager saveManager = coreGameManagers.GetSaveManager();
            CharacterData? paramCharacterData = cardEffectState.GetParamCharacterData();
            if (paramCharacterData == null)
            {
                yield break;
            }
            RoomState? room = cardEffectParams.GetSelectedRoom(roomManager);
            List<CharacterState> originalUnitsInRoom;
            int numSpawns = 0;
            using (GenericPools.GetList(out originalUnitsInRoom))
            {
                if (room != null)
                {
                    room.AddCharactersToList(originalUnitsInRoom, Team.Type.Heroes | Team.Type.Monsters);
                }
                if (!(room == null) && monsterManager.GetCanSpawnMonster(cardEffectParams.selectedRoom, null, paramCharacterData.GetSize(), ignoreCapacity: true))
                {
                    yield return monsterManager.CreateMonsterState(paramCharacterData, null, cardEffectParams.selectedRoom, delegate (CharacterState newCharacter)
                    {
                        if (newCharacter != null)
                        {
                            numSpawns++;
                        }
                    }, SpawnMode.BackSlot, null, null, recruitedUnit: false, null, null, null, isCardless: true, null, expectToFindSpawnPoint: true, cardEffectParams.playedCard);
                    if (!saveManager.PreviewMode)
                    {
                        yield return roomManager.GetRoomUI().CenterCharacters(room, skipDelay: false, fromEndOfRoomCombat: false, forceRecenter: true);
                    }
                    yield return roomManager.HandleRoomUnitOrderPossiblyChanged();
                }
            }
        }
    }
}