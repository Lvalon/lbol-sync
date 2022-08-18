using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Cards;
using LBoL.EntityLib.StatusEffects.Basic;

namespace LBoL.EntityLib.Cards.Neutral.Red;

[UsedImplicitly]
public sealed class ChengDefense : Card
{
	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		yield return DefenseAction();
		int item = Battle.CalculateBlockShield(this, Block.Block, 0f).block;
		if (item > 0)
		{
			yield return BuffAction<NextTurnGainBlock>(item);
		}
	}
}
