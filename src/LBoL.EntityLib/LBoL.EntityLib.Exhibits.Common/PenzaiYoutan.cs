using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Battle;

namespace LBoL.EntityLib.Exhibits.Common;

[UsedImplicitly]
public sealed class PenzaiYoutan : Exhibit
{
	protected override void OnEnterBattle()
	{
		HandleBattleEvent(Battle.ManaLosing, OnManaLosing);
	}

	private void OnManaLosing(ManaEventArgs args)
	{
		if (args.Cause == ActionCause.TurnEnd && !args.Value.IsEmpty)
		{
			NotifyActivating();
			args.CancelBy(this);
		}
	}
}
