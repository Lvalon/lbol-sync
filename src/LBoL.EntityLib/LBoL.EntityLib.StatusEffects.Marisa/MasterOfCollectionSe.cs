using LBoL.Base;
using LBoL.Base.Extensions;
using LBoL.Core;
using LBoL.Core.Cards;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;

namespace LBoL.EntityLib.StatusEffects.Marisa;

public sealed class MasterOfCollectionSe : StatusEffect
{
	protected override void OnAdded(Unit unit)
	{
		HandleOwnerEvent(Battle.CardRetaining, OnCardRetaining);
	}

	private void OnCardRetaining(CardEventArgs args)
	{
		Card card = args.Card;
		if (card.Cost.Amount > 0)
		{
			ManaColor[] array = card.Cost.EnumerateComponents().SampleManyOrAll(Level, GameRun.BattleRng);
			ManaGroup empty = ManaGroup.Empty;
			ManaColor[] array2 = array;
			foreach (ManaColor color in array2)
			{
				empty += ManaGroup.Single(color);
			}
			card.DecreaseBaseCost(empty);
		}
	}
}
