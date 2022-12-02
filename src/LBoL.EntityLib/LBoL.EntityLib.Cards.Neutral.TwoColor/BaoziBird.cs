using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;
using LBoL.Core.StatusEffects;

namespace LBoL.EntityLib.Cards.Neutral.TwoColor;

[UsedImplicitly]
public sealed class BaoziBird : Card
{
	protected override int AdditionalDamage => Battle.ExileZone.Count;

	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		if (selector.SelectedEnemy.HasStatusEffect<Graze>())
		{
			yield return new RemoveStatusEffectAction(selector.SelectedEnemy.GetStatusEffect<Graze>());
		}
		yield return DebuffAction<LockedOn>(selector.SelectedEnemy, Value1);
		yield return ConvertManaAction.PhilosophyRandomMana(Battle.BattleMana, Value2, GameRun.BattleRng);
	}
}
