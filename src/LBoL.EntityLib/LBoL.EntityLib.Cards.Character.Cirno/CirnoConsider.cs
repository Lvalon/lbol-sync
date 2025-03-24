using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Battle.Interactions;
using LBoL.Core.Cards;

namespace LBoL.EntityLib.Cards.Character.Cirno;

[UsedImplicitly]
public sealed class CirnoConsider : Card
{
	public override Interaction Precondition()
	{
		List<CirnoConsider> list = Library.CreateCards<CirnoConsider>(2, IsUpgraded).ToList();
		CirnoConsider cirnoConsider = list[0];
		CirnoConsider cirnoConsider2 = list[1];
		cirnoConsider.ChoiceCardIndicator = 1;
		cirnoConsider2.ChoiceCardIndicator = 2;
		cirnoConsider.SetBattle(Battle);
		cirnoConsider2.SetBattle(Battle);
		return new MiniSelectCardInteraction(list);
	}

	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		Card card = ((MiniSelectCardInteraction)precondition)?.SelectedCard;
		if (card != null)
		{
			if (card.ChoiceCardIndicator == 1)
			{
				yield return DefenseAction();
			}
			else
			{
				yield return new DrawManyCardAction(Value1);
			}
		}
	}
}
