using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;

namespace LBoL.EntityLib.Exhibits.Mythic;

[UsedImplicitly]
public sealed class PenglaiYuzhi : MythicExhibit
{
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
