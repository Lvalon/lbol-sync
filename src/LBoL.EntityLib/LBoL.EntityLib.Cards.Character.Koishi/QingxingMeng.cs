using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Cards;
using LBoL.EntityLib.StatusEffects.Koishi;

namespace LBoL.EntityLib.Cards.Character.Koishi;

[UsedImplicitly]
public sealed class QingxingMeng : Card
{
	public int Limit
	{
		get
		{
			if (Battle == null)
			{
				return Value1;
			}
			if (Battle.Player.HasStatusEffect<QingxingMengSe>())
			{
				return Battle.Player.GetStatusEffect<QingxingMengSe>().Level + Value1;
			}
			return Value1;
		}
	}

	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		yield return BuffAction<QingxingMengSe>(Value1);
	}
}
