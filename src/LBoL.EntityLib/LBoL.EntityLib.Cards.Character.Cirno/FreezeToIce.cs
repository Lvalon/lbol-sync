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

namespace LBoL.EntityLib.Cards.Character.Cirno;

[UsedImplicitly]
public sealed class FreezeToIce : Card
{
	public override Interaction Precondition()
	{
		if (IsUpgraded)
		{
			List<Card> list = (from card in Battle.HandZone.Concat(Battle.DrawZoneToShow).Concat(Battle.DiscardZone)
				where card != this
				select card).ToList();
			if (!list.Empty())
			{
				return new SelectCardInteraction(0, Value1, list);
			}
			return null;
		}
		List<Card> list2 = Battle.HandZone.Where((Card card) => card != this).ToList();
		if (!list2.Empty())
		{
			return new SelectHandInteraction(0, Value1, list2);
		}
		return null;
	}

	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		if (precondition != null)
		{
			IReadOnlyList<Card> cards = (IsUpgraded ? ((SelectCardInteraction)precondition).SelectedCards : ((SelectHandInteraction)precondition).SelectedCards);
			if (cards.Count > 0)
			{
				yield return new ExileManyCardAction(cards);
				yield return new AddCardsToDrawZoneAction(Library.CreateCards<IceWing>(cards.Count), DrawZoneTarget.Random);
			}
		}
	}
}
