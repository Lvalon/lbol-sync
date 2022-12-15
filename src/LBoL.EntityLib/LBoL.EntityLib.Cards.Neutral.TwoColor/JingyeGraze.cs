using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Cards;
using LBoL.Core.StatusEffects;

namespace LBoL.EntityLib.Cards.Neutral.TwoColor;

[UsedImplicitly]
public sealed class JingyeGraze : Card
{
	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		yield return BuffAction<Graze>(Value1);
		if (Battle.Player.HasStatusEffect<Graze>())
		{
			yield return BuffAction<TempFirepower>(Value2 * Battle.Player.GetStatusEffect<Graze>().Level);
		}
	}
}
