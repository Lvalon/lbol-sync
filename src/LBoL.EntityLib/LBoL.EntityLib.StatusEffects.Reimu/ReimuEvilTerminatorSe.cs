using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;

namespace LBoL.EntityLib.StatusEffects.Reimu;

[UsedImplicitly]
public sealed class ReimuEvilTerminatorSe : StatusEffect
{
	[UsedImplicitly]
	public ManaGroup Mana => ManaGroup.Philosophies(Level);

	protected override void OnAdded(Unit unit)
	{
		ReactOwnerEvent(Battle.EnemyDied, OnEnemyDied);
	}

	private IEnumerable<BattleAction> OnEnemyDied(DieEventArgs arg)
	{
		if (!Battle.BattleShouldEnd)
		{
			NotifyActivating();
			yield return new GainManaAction(Mana);
		}
	}
}
