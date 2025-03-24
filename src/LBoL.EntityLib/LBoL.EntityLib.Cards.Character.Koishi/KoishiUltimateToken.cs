using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;
using UnityEngine;

namespace LBoL.EntityLib.Cards.Character.Koishi;

[UsedImplicitly]
public sealed class KoishiUltimateToken : Card
{
	[UsedImplicitly]
	public ManaGroup TotalMana => Mana * Value2;

	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		string gunName = "生命绽放" + Mathf.Clamp(Value2 - 1, 0, 5);
		yield return AttackAction(selector, new GunPair(gunName, GunType.Single));
		if (!Battle.BattleShouldEnd)
		{
			yield return new GainManaAction(TotalMana);
		}
	}

	public override IEnumerable<BattleAction> OnRetain()
	{
		if (Zone == CardZone.Hand)
		{
			DeltaDamage += Value1;
			int deltaValue = DeltaValue2 + 1;
			DeltaValue2 = deltaValue;
		}
		return null;
	}
}
