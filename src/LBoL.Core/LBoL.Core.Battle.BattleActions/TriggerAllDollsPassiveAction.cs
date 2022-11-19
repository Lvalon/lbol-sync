using System.Collections.Generic;
using LBoL.Core.Units;

namespace LBoL.Core.Battle.BattleActions;

public sealed class TriggerAllDollsPassiveAction : SimpleAction
{
	protected override void ResolvePhase()
	{
		React(new Reactor(ResolvePhaseEnumerator()));
	}

	private IEnumerable<BattleAction> ResolvePhaseEnumerator()
	{
		IReadOnlyList<Doll> dolls = Battle.Player.Dolls;
		foreach (Doll item in dolls)
		{
			yield return new TriggerDollPassiveAction(item);
		}
	}
}
