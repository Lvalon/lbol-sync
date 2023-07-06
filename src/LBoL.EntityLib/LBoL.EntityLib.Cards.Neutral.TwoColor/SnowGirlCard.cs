using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Cards;
using LBoL.EntityLib.StatusEffects.Cirno;

namespace LBoL.EntityLib.Cards.Neutral.TwoColor;

[UsedImplicitly]
public sealed class SnowGirlCard : Card
{
	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		for (int i = 0; i < Value1; i++)
		{
			if (Battle.BattleShouldEnd)
			{
				break;
			}
			yield return DebuffAction<Cold>(selector.GetEnemy(Battle), 0, 0, 0, 0, startAutoDecreasing: true, 0.1f);
		}
	}
}
