using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Cards;
using LBoL.Core.Units;
using LBoL.EntityLib.StatusEffects.Cirno;

namespace LBoL.EntityLib.Cards.Character.Cirno;

[UsedImplicitly]
public sealed class DeepFreeze : Card
{
	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		yield return AttackAction(selector.GetUnits(Battle));
		if (Battle.BattleShouldEnd)
		{
			yield break;
		}
		foreach (Unit item in from enemy in selector.GetUnits(Battle)
			where enemy.IsAlive
			select enemy)
		{
			if (item.HasStatusEffect<Cold>() && !item.HasStatusEffect<IceVulnerable>())
			{
				yield return DebuffAction<IceVulnerable>(item, 0, 0, 0, 0, startAutoDecreasing: true, 0.1f);
			}
			else
			{
				yield return DebuffAction<Cold>(item, 0, 0, 0, 0, startAutoDecreasing: true, 0.1f);
			}
		}
	}
}
