using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Cards;

namespace LBoL.EntityLib.Cards.Neutral.TwoColor;

[UsedImplicitly]
public sealed class MeilingRain : Card
{
	[UsedImplicitly]
	public int AttackTimes
	{
		get
		{
			ManaGroup? pendingManaUsage = PendingManaUsage;
			if (pendingManaUsage.HasValue)
			{
				ManaGroup valueOrDefault = pendingManaUsage.GetValueOrDefault();
				return SynergyAmount(valueOrDefault, ManaColor.Philosophy) + 1;
			}
			return 1;
		}
	}

	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		CardGuns = new Guns(GunName, AttackTimes);
		foreach (GunPair gunPair in CardGuns.GunPairs)
		{
			yield return AttackAction(selector, gunPair);
		}
	}
}
