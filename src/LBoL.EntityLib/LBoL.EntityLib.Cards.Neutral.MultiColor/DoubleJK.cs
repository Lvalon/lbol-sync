using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Cards;
using LBoL.EntityLib.StatusEffects.Neutral.MultiColor;

namespace LBoL.EntityLib.Cards.Neutral.MultiColor;

[UsedImplicitly]
public sealed class DoubleJK : Card
{
	public int LimitCard
	{
		get
		{
			if (Battle == null)
			{
				return Value1;
			}
			DoubleJKSe statusEffect = Battle.Player.GetStatusEffect<DoubleJKSe>();
			if (statusEffect == null)
			{
				return Value1;
			}
			return statusEffect.Level + 1;
		}
	}

	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		yield return BuffAction<DoubleJKSe>(0, 0, LimitCard);
	}
}
