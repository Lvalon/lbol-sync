using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Cards;
using LBoL.Core.StatusEffects;

namespace LBoL.EntityLib.Cards.Neutral.Red;

[UsedImplicitly]
public sealed class YongyiAttack : Card
{
	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		int num = Value1;
		if (Battle.Player.HasStatusEffect<TempFirepower>())
		{
			num++;
		}
		Guns guns = new Guns(GunName, num);
		foreach (GunPair gunPair in guns.GunPairs)
		{
			yield return AttackAction(selector, gunPair);
		}
	}
}
