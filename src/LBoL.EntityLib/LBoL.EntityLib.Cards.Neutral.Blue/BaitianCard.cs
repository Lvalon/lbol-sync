using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;

namespace LBoL.EntityLib.Cards.Neutral.Blue;

[UsedImplicitly]
public sealed class BaitianCard : Card
{
	public override bool DiscardCard => true;

	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		int count = Battle.HandZone.Count;
		yield return new DiscardManyAction(Battle.HandZone);
		if (!Battle.BattleShouldEnd)
		{
			yield return new DrawManyCardAction(count);
		}
	}
}
