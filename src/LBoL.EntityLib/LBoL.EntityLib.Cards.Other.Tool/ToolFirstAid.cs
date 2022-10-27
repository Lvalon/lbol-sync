using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;
using LBoL.Core.StatusEffects;

namespace LBoL.EntityLib.Cards.Other.Tool;

[UsedImplicitly]
public sealed class ToolFirstAid : Card
{
	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		List<StatusEffect> list = Battle.Player.StatusEffects.Where((StatusEffect se) => se.Type == StatusEffectType.Negative).ToList();
		yield return PerformAction.Sfx("JingHua");
		foreach (StatusEffect item in list)
		{
			yield return new RemoveStatusEffectAction(item);
		}
		yield return new HealAction(Battle.Player, Battle.Player, Value1);
	}
}
