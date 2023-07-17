using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Cards;

namespace LBoL.EntityLib.Cards.Neutral.Green;

[UsedImplicitly]
public sealed class YouxiangMoon : Card
{
	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		yield return BuffAction<YouxiangMoonSe>(1);
		if (IsUpgraded)
		{
			YouxiangMoonSe statusEffect = Battle.Player.GetStatusEffect<YouxiangMoonSe>();
			if (statusEffect != null)
			{
				yield return statusEffect.TakeEffect();
			}
		}
	}
}
