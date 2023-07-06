using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Cards;
using LBoL.EntityLib.Cards.Character.Cirno.Friend;
using LBoL.EntityLib.StatusEffects.Cirno;

namespace LBoL.EntityLib.Cards.Character.Cirno;

[UsedImplicitly]
public sealed class Blizzard : Card
{
	public override bool Triggered
	{
		get
		{
			if (Battle != null)
			{
				return Battle.HandZone.Any((Card card) => card is LeidiFriend && card.Summoned);
			}
			return false;
		}
	}

	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		yield return AttackAction(selector);
		if (Battle.BattleShouldEnd)
		{
			yield break;
		}
		foreach (BattleAction item in DebuffAction<Cold>(Battle.AllAliveEnemies, 0, 0, 0, 0, startAutoDecreasing: true, 0.1f))
		{
			yield return item;
		}
		if (PlayInTriggered)
		{
			yield return BuffAction<ExtraBlizzard>(RawDamage);
		}
	}
}
