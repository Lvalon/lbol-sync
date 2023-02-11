using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.StatusEffects;

namespace LBoL.EntityLib.Exhibits.Adventure;

[UsedImplicitly]
public sealed class Dianshiji : Exhibit
{
	protected override void OnEnterBattle()
	{
		HandleBattleEvent(Owner.StatusEffectAdding, OnStatusEffectAdding);
	}

	private void OnStatusEffectAdding(StatusEffectApplyEventArgs args)
	{
		if (args.Effect is Weak)
		{
			args.CancelBy(this);
			NotifyActivating();
		}
	}
}
