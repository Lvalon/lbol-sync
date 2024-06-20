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
		if (Battle.Player.HasStatusEffect<MoodPassion>())
		{
			foreach (BattleAction item in DebuffAction<Vulnerable>(selector.GetUnits(Battle), 0, Value1))
			{
				yield return item;
			}
		}
		else
		{
			yield return BuffAction<MoodPassion>();
		}
	}
}
