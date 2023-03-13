using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Units;

namespace LBoL.EntityLib.Exhibits.Mythic;

[UsedImplicitly]
public sealed class PenglaiYuzhi : Exhibit
{
	protected override void OnAdded(PlayerUnit player)
	{
		if (GameRun.Difficulty == GameDifficulty.Easy)
		{
			GameRun.TrueEndingBlockers.Add(this);
		}
	}

	protected override void OnRemoved(PlayerUnit player)
	{
		GameRun.TrueEndingBlockers.Remove(this);
	}

	protected override void OnEnterBattle()
	{
		HandleBattleEvent(Battle.ManaGaining, OnManaGaining);
		HandleBattleEvent(Battle.ManaLosing, OnManaLosing);
	}

	private void OnManaGaining(ManaEventArgs args)
	{
		if (args.Value.WithPhilosophy(0) != ManaGroup.Empty)
		{
			NotifyActivating();
			args.Value = ManaGroup.Philosophies(args.Value.Amount);
			args.AddModifier(this);
		}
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
