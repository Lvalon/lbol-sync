using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;
using LBoL.EntityLib.Cards.Character.Sakuya;

namespace LBoL.EntityLib.StatusEffects.Sakuya;

[UsedImplicitly]
public sealed class KnifeWithLockedOn : StatusEffect
{
	protected override void OnAdded(Unit unit)
	{
		ReactOwnerEvent(Battle.CardUsed, OnCardUsed);
	}

	private IEnumerable<BattleAction> OnCardUsed(CardUsingEventArgs args)
	{
		if (args.Card is Knife)
		{
			EnemyUnit selectedEnemy = args.Selector.SelectedEnemy;
			if (selectedEnemy.IsAlive)
			{
				yield return new ApplyStatusEffectAction<LockedOn>(selectedEnemy, Level);
			}
		}
	}
}
