using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;
using LBoL.EntityLib.StatusEffects.Others;

namespace LBoL.EntityLib.Cards.Neutral.TwoColor;

[UsedImplicitly]
public sealed class PoisonTeaParty : Card
{
	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		yield return DebuffAction<Poison>(selector.SelectedEnemy, Value1);
		Poison statusEffect = selector.SelectedEnemy.GetStatusEffect<Poison>();
		if (statusEffect != null)
		{
			yield return new CastBlockShieldAction(Battle.Player, Battle.Player, new BlockInfo(statusEffect.Level));
		}
	}
}
