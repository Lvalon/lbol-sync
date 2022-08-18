using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Cards;

namespace LBoL.EntityLib.Cards.Neutral.Red;

[UsedImplicitly]
public sealed class YongyiAttack : Card
{
	public override ManaGroup GetXCostFromPooled(ManaGroup pooledMana)
	{
		return pooledMana;
	}

	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		int num = SynergyAmount(consumingMana, ManaColor.Any);
		if (num <= 0)
		{
			yield break;
		}
		Guns guns = new Guns(GunName, num);
		foreach (GunPair gunPair in guns.GunPairs)
		{
			yield return AttackAction(selector, gunPair);
		}
	}
}
