using System.Collections.Generic;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;
using LBoL.EntityLib.StatusEffects.Others;

namespace LBoL.EntityLib.Cards.Other.Enemy;

public sealed class LarvaCure : Card
{
	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		if (Battle.Player.HasStatusEffect<Poison>())
		{
			yield return PerformAction.Sfx("JingHua");
			yield return PerformAction.Effect(Battle.Player, "JingHua");
			yield return new RemoveStatusEffectAction(Battle.Player.GetStatusEffect<Poison>());
		}
	}
}
