using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Cards;

namespace LBoL.EntityLib.Cards.Character.Marisa;

[UsedImplicitly]
public sealed class RedLaser : Card
{
	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		if (IsUpgraded)
		{
			CardGuns = new Guns(GunName, Value1);
			foreach (GunPair gunPair in CardGuns.GunPairs)
			{
				yield return AttackAction(selector, gunPair);
			}
		}
		else if (Overdrive(Value2))
		{
			yield return OverdriveAction(Value2);
			CardGuns = new Guns(GunName, Value1);
			foreach (GunPair gunPair2 in CardGuns.GunPairs)
			{
				yield return AttackAction(selector, gunPair2);
			}
		}
		else
		{
			CardGuns = new Guns(GunName);
			yield return AttackAction(selector);
		}
	}
}
