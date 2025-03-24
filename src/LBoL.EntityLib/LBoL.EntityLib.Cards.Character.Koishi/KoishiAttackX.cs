using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;

namespace LBoL.EntityLib.Cards.Character.Koishi;

[UsedImplicitly]
public sealed class KoishiAttackX : Card
{
	public override ManaGroup GetXCostFromPooled(ManaGroup pooledMana)
	{
		if (pooledMana.Amount % 2 == 0)
		{
			return pooledMana;
		}
		if (pooledMana.Philosophy > 0)
		{
			return pooledMana - ManaGroup.Single(ManaColor.Philosophy);
		}
		foreach (ManaColor item in ManaColors.WUBRGC)
		{
			if (pooledMana.GetValue(item) > 0)
			{
				return pooledMana - ManaGroup.Single(item);
			}
		}
		return pooledMana;
	}

	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		int amount = SynergyAmount(consumingMana, ManaColor.Any, 2);
		if (amount <= 0)
		{
			yield break;
		}
		Guns guns = new Guns(GunName, amount);
		foreach (GunPair gunPair in guns.GunPairs)
		{
			yield return AttackAction(selector, gunPair);
		}
		if (!Battle.BattleShouldEnd)
		{
			yield return new GainManaAction(Mana * amount);
		}
	}
}
