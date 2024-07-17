using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;

namespace LBoL.EntityLib.Exhibits.Shining;

[UsedImplicitly]
public sealed class XianzheShi : ShiningExhibit
{
	protected override void OnEnterBattle()
	{
		HandleBattleEvent(Battle.ManaLosing, OnManaLosing);
	}

	private void OnManaLosing(ManaEventArgs args)
	{
		if (args.Cause == ActionCause.TurnEnd && args.Value.Philosophy > 0)
		{
			NotifyActivating();
			args.Value -= ManaGroup.Philosophies(args.Value.Philosophy);
			args.AddModifier(this);
		}
	}
}
