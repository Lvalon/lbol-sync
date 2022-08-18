using System.Collections.Generic;
using System.Linq;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;
using LBoL.Core.Units;
using LBoL.EntityLib.StatusEffects.Sakuya;

namespace LBoL.EntityLib.Cards.Character.Sakuya;

public sealed class RSakuyaWW2 : Card
{
	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		if (Battle.Player.HasStatusEffect<EternalMeekSe>())
		{
			Battle.Player.GetStatusEffect<EternalMeekSe>().Trigger = false;
		}
		return from target in selector.GetUnits(Battle)
			select new ApplyStatusEffectAction<EternalMeekSe>(target, Value1);
	}
}
