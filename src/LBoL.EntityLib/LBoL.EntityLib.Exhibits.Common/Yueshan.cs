using JetBrains.Annotations;
using LBoL.Base.Extensions;
using LBoL.Core;
using LBoL.Core.Battle;

namespace LBoL.EntityLib.Exhibits.Common;

[UsedImplicitly]
public sealed class Yueshan : Exhibit
{
	protected override void OnEnterBattle()
	{
		HandleBattleEvent(Owner.BlockShieldLosing, OnBlockShieldLosing);
	}

	private void OnBlockShieldLosing(BlockShieldEventArgs args)
	{
		if (args.Cause == ActionCause.TurnStart && args.Block > 0f)
		{
			args.Block = (args.Block / 2f).FloorToInt();
			args.AddModifier(this);
			NotifyActivating();
		}
	}
}
