using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;

namespace LBoL.EntityLib.Cards.Neutral.TwoColor;

[UsedImplicitly]
public sealed class LongArm : Card
{
	public override bool Triggered
	{
		get
		{
			if (Battle != null)
			{
				return Battle.HandZone.Count >= Value1;
			}
			return false;
		}
	}

	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		yield return AttackAction(selector);
		if (!Battle.BattleShouldEnd && TriggeredAnyhow)
		{
			yield return new GainManaAction(Mana);
		}
	}
}
