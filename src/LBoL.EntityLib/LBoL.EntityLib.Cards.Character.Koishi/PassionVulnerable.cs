using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Cards;
using LBoL.Core.StatusEffects;
using LBoL.EntityLib.StatusEffects.Koishi;

namespace LBoL.EntityLib.Cards.Character.Koishi;

[UsedImplicitly]
public sealed class PassionVulnerable : Card
{
	public override bool Triggered
	{
		get
		{
			if (Battle != null)
			{
				return Battle.Player.HasStatusEffect<MoodPassion>();
			}
			return false;
		}
	}

	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		if (TriggeredAnyhow)
		{
			foreach (BattleAction item in DebuffAction<Vulnerable>(selector.GetUnits(Battle), 0, Value1))
			{
				yield return item;
			}
			if (Value2 <= 0)
			{
				yield break;
			}
			foreach (BattleAction item2 in DebuffAction<LockedOn>(selector.GetUnits(Battle), Value2))
			{
				yield return item2;
			}
		}
		else
		{
			yield return BuffAction<MoodPassion>();
		}
	}
}
