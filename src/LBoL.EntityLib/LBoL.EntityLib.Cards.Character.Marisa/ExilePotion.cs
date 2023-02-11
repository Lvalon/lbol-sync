using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Base.Extensions;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Battle.Interactions;
using LBoL.Core.Cards;

namespace LBoL.EntityLib.Cards.Character.Marisa;

[UsedImplicitly]
public sealed class ExilePotion : Card
{
	public override Interaction Precondition()
	{
		List<Card> list = (IsUpgraded ? (from card in Battle.HandZone.Concat(Battle.DrawZoneIndexOrder).Concat(Battle.DiscardZone)
			where card != this
			select card).ToList() : Battle.HandZone.Where((Card card) => card != this).ToList());
		if (!list.Empty())
		{
			return new SelectCardInteraction(0, Value1, list);
		}
		return null;
	}

	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		if (precondition != null)
		{
			IReadOnlyList<Card> cards = ((SelectCardInteraction)precondition).SelectedCards;
			if (cards.Count > 0)
			{
				yield return new ExileManyCardAction(cards);
				yield return new AddCardsToDiscardAction(Library.CreateCards<Potion>(cards.Count));
			}
		}
	}
}
