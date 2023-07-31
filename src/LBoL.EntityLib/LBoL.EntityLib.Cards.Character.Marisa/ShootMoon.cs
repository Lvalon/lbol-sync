using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Cards;
using LBoL.Core.StatusEffects;

namespace LBoL.EntityLib.Cards.Character.Marisa;

[UsedImplicitly]
public sealed class ShootMoon : Card
{
	[UsedImplicitly]
	public int AttackTimes => 2;

	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		CardGuns = new Guns(GunName, AttackTimes);
		foreach (GunPair gunPair in CardGuns.GunPairs)
		{
			yield return AttackAction(selector, gunPair);
		}
		if (!Battle.BattleShouldEnd && Overdrive(Value2))
		{
			yield return OverdriveAction(Value2);
			yield return BuffAction<Graze>(Value1);
		}
	}
}
