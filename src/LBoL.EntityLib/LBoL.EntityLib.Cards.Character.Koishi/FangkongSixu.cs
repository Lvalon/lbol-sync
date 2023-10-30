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
using LBoL.EntityLib.StatusEffects.Koishi;

namespace LBoL.EntityLib.Cards.Character.Koishi;

[UsedImplicitly]
public sealed class FangkongSixu : Card
{
	public override Interaction Precondition()
	{
		List<Card> list = Battle.HandZone.Where((Card card) => card != this).ToList();
		if (!list.Empty())
		{
			return new SelectCardInteraction(0, 99, list);
		}
		return null;
	}

	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		if (precondition != null)
		{
			IReadOnlyList<Card> selectedCards = ((SelectCardInteraction)precondition).SelectedCards;
			int cardCount = selectedCards.Count();
			if (cardCount > 0)
			{
				yield return new DiscardManyAction(selectedCards);
				yield return new CastBlockShieldAction(Battle.Player, Battle.Player, cardCount * Value1, 0);
			}
			if (Battle.Player.HasStatusEffect<MindPeace>())
			{
				yield return new RemoveStatusEffectAction(Battle.Player.GetStatusEffect<MindPeace>());
			}
			if (Battle.Player.HasStatusEffect<MindPassion>())
			{
				yield return new RemoveStatusEffectAction(Battle.Player.GetStatusEffect<MindPassion>());
			}
			if (Battle.Player.HasStatusEffect<MindEnlight>())
			{
				yield return new RemoveStatusEffectAction(Battle.Player.GetStatusEffect<MindEnlight>());
			}
		}
	}
}
