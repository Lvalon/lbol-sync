using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Cards;
using LBoL.EntityLib.Cards.Character.Reimu;

namespace LBoL.EntityLib.Cards.Neutral.TwoColor;

[UsedImplicitly]
public sealed class ShuihuoCard : YinyangCardBase
{
	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		yield return AttackAction(selector);
		yield return DefenseAction(cast: false);
	}

	public override IEnumerable<BattleAction> OnRetain()
	{
		if (Zone == CardZone.Hand)
		{
			DeltaDamage += Value1;
			DeltaBlock += Value1;
		}
		return null;
	}
}
