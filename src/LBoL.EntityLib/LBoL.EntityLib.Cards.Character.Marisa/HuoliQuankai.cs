using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Cards;
using LBoL.Core.StatusEffects;

namespace LBoL.EntityLib.Cards.Character.Marisa;

[UsedImplicitly]
public sealed class HuoliQuankai : Card
{
	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		yield return BuffAction<BurstUpgrade>();
		if (IsUpgraded)
		{
			yield return BuffAction<Burst>(1);
		}
		else
		{
			yield return BuffAction<Charging>(Value1);
		}
	}
}
