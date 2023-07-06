using System.Collections.Generic;
using LBoL.Base;
using LBoL.Base.Extensions;

namespace LBoL.Core.Battle.BattleActions;

public class LockRandomTurnManaAction : SimpleAction
{
	private readonly int _count;

	public override bool IsCanceled => false;

	public LockRandomTurnManaAction(int count)
	{
		_count = count;
	}

	protected override void ResolvePhase()
	{
		React(new Reactor(ResolvePhaseEnumerator()));
	}

	private IEnumerable<BattleAction> ResolvePhaseEnumerator()
	{
		ManaColor[] components = (Battle.BaseTurnMana - Battle.LockedTurnMana).EnumerateComponents().SampleManyOrAll(_count, Battle.GameRun.BattleRng);
		yield return new LockTurnManaAction(ManaGroup.FromComponents(components));
	}
}
