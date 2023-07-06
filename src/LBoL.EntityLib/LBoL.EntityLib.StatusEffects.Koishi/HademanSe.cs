using System.Linq;
using LBoL.Base;
using LBoL.Base.Extensions;
using LBoL.Core;
using LBoL.Core.Cards;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;

namespace LBoL.EntityLib.StatusEffects.Koishi;

public sealed class HademanSe : StatusEffect
{
	private bool _remove;

	protected override void OnAdded(Unit unit)
	{
		HandleOwnerEvent(Battle.CardUsing, OnCardUsing);
		HandleOwnerEvent(Battle.CardUsed, OnCardUsed);
	}

	private void OnCardUsing(CardUsingEventArgs args)
	{
		if (args.Card.Cost.Corrected.Amount > 0)
		{
			_remove = true;
		}
	}

	private void OnCardUsed(CardUsingEventArgs args)
	{
		if (_remove)
		{
			for (int i = 0; i < Level; i++)
			{
				Card card = Battle.HandZone.Where((Card c) => c.Cost.Corrected.Amount > 0).Sample(Battle.GameRun.BattleRng);
				if (card != null)
				{
					ManaColor[] components = card.Cost.EnumerateComponents().SampleManyOrAll(1, GameRun.BattleRng);
					card.DecreaseBaseCost(ManaGroup.FromComponents(components));
				}
			}
		}
		_remove = false;
	}
}
