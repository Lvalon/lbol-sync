using LBoL.Base;
using LBoL.ConfigData;
using LBoL.Core;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;
using LBoL.Core.Randoms;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;

namespace LBoL.EntityLib.StatusEffects.Koishi;

public sealed class QingxingMengSe : StatusEffect
{
	public override string PreventCardUsageMessage => "ErrorChat.CardHuiye".Localize();

	protected override void OnAdded(Unit unit)
	{
		Count++;
		HandleOwnerEvent(Battle.Player.TurnStarted, OnTurnStarted);
		HandleOwnerEvent(Battle.CardUsed, OnCardUsed);
	}

	private void OnTurnStarted(UnitEventArgs args)
	{
		Count = Level;
		Card[] array = Battle.RollCardsWithoutManaLimit(new CardWeightTable(RarityWeightTable.BattleCard, OwnerWeightTable.AllOnes, CardTypeWeightTable.CanBeLoot), Level, (CardConfig config) => config.Rarity == Rarity.Rare && !config.IsXCost);
		Card[] array2 = array;
		foreach (Card obj in array2)
		{
			obj.SetTurnCost(ManaGroup.Anys(1));
			obj.IsEthereal = true;
			obj.IsExile = true;
		}
		React(new AddCardsToHandAction(array));
	}

	private void OnCardUsed(CardUsingEventArgs args)
	{
		if (args.Card.Config.Rarity == Rarity.Rare)
		{
			Count--;
		}
	}

	public override bool ShouldPreventCardUsage(Card card)
	{
		if (Count <= 0 && card.Config.Rarity == Rarity.Rare)
		{
			return true;
		}
		return false;
	}
}
