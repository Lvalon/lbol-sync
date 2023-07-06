using System.Collections.Generic;

namespace LBoL.Core.Battle.BattleActions;

public class UnlockAllTurnManaAction : SimpleAction
{
	public override bool IsCanceled => false;

	protected override void ResolvePhase()
	{
		React(new Reactor(ResolvePhaseEnumerator()));
	}

	private IEnumerable<BattleAction> ResolvePhaseEnumerator()
	{
		if (!Battle.LockedTurnMana.IsEmpty)
		{
			yield return new UnlockTurnManaAction(Battle.LockedTurnMana);
		}
	}
}
