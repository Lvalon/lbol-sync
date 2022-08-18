using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;
using LBoL.EntityLib.Cards.Neutral.NoColor;

namespace LBoL.EntityLib.Cards.Character.Marisa;

[UsedImplicitly]
public sealed class RedGiantStar : Card
{
	public override bool Triggered
	{
		get
		{
			if (Battle == null)
			{
				return false;
			}
			if (Battle.BattleCardHistory.Count == 0)
			{
				return false;
			}
			return Battle.BattleCardHistory.Last().Config.Colors.Contains(ManaColor.Red);
		}
	}

	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		yield return AttackAction(selector);
		if (PlayInTriggered)
		{
			yield return new AddCardsToHandAction(Library.CreateCard<RManaCard>());
		}
	}
}
