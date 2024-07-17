using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;
using LBoL.Core.Randoms;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;
using LBoL.EntityLib.Cards.Character.Sakuya;

namespace LBoL.EntityLib.StatusEffects.Sakuya;

[UsedImplicitly]
public sealed class BladePowerSe : StatusEffect
{
	[UsedImplicitly]
	public ManaGroup Mana => ManaGroup.Empty;

	protected override void OnAdded(Unit unit)
	{
		ReactOwnerEvent(Battle.CardUsed, OnCardUsed);
	}

	private IEnumerable<BattleAction> OnCardUsed(CardUsingEventArgs args)
	{
		if (!Battle.BattleShouldEnd && args.Card is Knife)
		{
			NotifyActivating();
			Card[] array = Battle.RollCards(new CardWeightTable(RarityWeightTable.BattleCard, OwnerWeightTable.Valid, CardTypeWeightTable.OnlyAttack), Level);
			Card[] array2 = array;
			foreach (Card obj in array2)
			{
				obj.SetTurnCost(Mana);
				obj.IsEthereal = true;
				obj.IsExile = true;
			}
			yield return new AddCardsToHandAction(array);
		}
	}
}
