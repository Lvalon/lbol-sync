using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.ConfigData;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;
using LBoL.Core.Randoms;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;
using UnityEngine;

namespace LBoL.EntityLib.StatusEffects.Neutral.MultiColor;

public sealed class BailianFireSe : StatusEffect
{
	[UsedImplicitly]
	public ManaGroup Mana => ManaGroup.Anys(1);

	protected override void OnAdded(Unit unit)
	{
		if (!(unit is PlayerUnit))
		{
			Debug.LogError(DebugName + " should not apply to non-player unit.");
		}
		ReactOwnerEvent(Owner.TurnStarted, OnOwnerTurnStarted);
	}

	private IEnumerable<BattleAction> OnOwnerTurnStarted(UnitEventArgs args)
	{
		if (!Battle.BattleShouldEnd)
		{
			yield return TakeEffect();
		}
	}

	public BattleAction TakeEffect()
	{
		NotifyActivating();
		Card[] array = Battle.RollCards(new CardWeightTable(RarityWeightTable.BattleCard, OwnerWeightTable.Valid, CardTypeWeightTable.CanBeLoot), Level, (CardConfig config) => config.Type == CardType.Skill);
		Card[] array2 = array;
		foreach (Card obj in array2)
		{
			obj.SetTurnCost(Mana);
			obj.IsEthereal = true;
			obj.IsExile = true;
		}
		return new AddCardsToHandAction(array);
	}
}
