using LBoL.Base;
using LBoL.Base.Extensions;
using LBoL.Core;
using LBoL.Core.Cards;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;

namespace LBoL.EntityLib.StatusEffects.Neutral.Green;

public sealed class EryanManaSe : StatusEffect
{
	protected override void OnAdded(Unit unit)
	{
		HandleOwnerEvent(Battle.CardUsed, OnCardUsed);
	}

	private void OnCardUsed(CardUsingEventArgs args)
	{
		Card card = args.Card;
		if (card.Cost.Amount > 0)
		{
			ManaColor[] components = card.Cost.EnumerateComponents().SampleManyOrAll(Level, GameRun.BattleRng);
			card.DecreaseBaseCost(ManaGroup.FromComponents(components));
		}
	}
}
