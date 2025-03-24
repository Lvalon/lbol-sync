using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Battle.Interactions;
using LBoL.Core.Cards;

namespace LBoL.EntityLib.Cards.Neutral.Blue;

[UsedImplicitly]
public sealed class HatateDiscard : Card
{
	private List<Card> _allHand;

	public override bool DiscardCard => true;

	public override Interaction Precondition()
	{
		List<Card> list = Battle.HandZone.Where((Card hand) => hand != this).ToList();
		if (list.Count <= Value1)
		{
			_allHand = list;
		}
		if (list.Count <= Value1)
		{
			return null;
		}
		return new SelectHandInteraction(Value1, Value2, list);
	}

	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		if (precondition != null)
		{
			IReadOnlyList<Card> selectedCards = ((SelectHandInteraction)precondition).SelectedCards;
			if (selectedCards != null)
			{
				yield return new DiscardManyAction(selectedCards);
			}
		}
		else if (_allHand.Count > 0)
		{
			yield return new DiscardManyAction(_allHand);
			_allHand = null;
		}
		yield return new GainManaAction(Mana);
	}
}
