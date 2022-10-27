using System.Linq;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Base.Extensions;
using LBoL.Core;
using LBoL.Core.Cards;

namespace LBoL.EntityLib.JadeBoxes;

[UsedImplicitly]
public sealed class SlowMana : JadeBox
{
	protected override void OnEnterBattle()
	{
		foreach (Card item in from card in Battle.EnumerateAllCards()
			where card.Config.Rarity != Rarity.Common
			select card)
		{
			item.IncreaseBaseCost(ManaGroup.Anys(1));
		}
		HandleBattleEvent(Battle.CardUsed, OnCardUsed);
	}

	private void OnCardUsed(CardUsingEventArgs args)
	{
		Card card = args.Card;
		if (card.Config.Rarity != Rarity.Common && card.Cost.Amount > 0)
		{
			ManaColor[] components = card.Cost.EnumerateComponents().SampleManyOrAll(Value1, GameRun.BattleRng);
			card.DecreaseBaseCost(ManaGroup.FromComponents(components));
		}
	}
}
