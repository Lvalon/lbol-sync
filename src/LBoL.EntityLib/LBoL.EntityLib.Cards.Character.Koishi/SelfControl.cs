using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.Interactions;
using LBoL.Core.Cards;
using LBoL.EntityLib.StatusEffects.Koishi;

namespace LBoL.EntityLib.Cards.Character.Koishi;

[UsedImplicitly]
public sealed class SelfControl : Card
{
	public override Interaction Precondition()
	{
		List<SelfControl> list = Library.CreateCards<SelfControl>(2, IsUpgraded).ToList();
		SelfControl selfControl = list[0];
		SelfControl selfControl2 = list[1];
		selfControl.ChoiceCardIndicator = 1;
		selfControl2.ChoiceCardIndicator = 2;
		selfControl.SetBattle(Battle);
		selfControl2.SetBattle(Battle);
		return new MiniSelectCardInteraction(list);
	}

	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		Card card = ((MiniSelectCardInteraction)precondition)?.SelectedCard;
		if (card != null)
		{
			if (card.ChoiceCardIndicator == 1)
			{
				yield return BuffAction<MoodPassion>();
			}
			else
			{
				yield return BuffAction<MoodPeace>();
			}
		}
		yield return BuffAction<SelfControlSe>(Value1, 0, 0, Value2);
	}
}
