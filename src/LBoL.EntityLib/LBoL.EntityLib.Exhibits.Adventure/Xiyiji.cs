using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.StatusEffects;

namespace LBoL.EntityLib.Exhibits.Adventure;

[UsedImplicitly]
public sealed class Xiyiji : Exhibit
{
	protected override void OnEnterBattle()
	{
		HandleBattleEvent(Owner.StatusEffectAdding, OnStatusEffectAdding);
	}

	private void OnStatusEffectAdding(StatusEffectApplyEventArgs args)
	{
		if (args.Effect is Vulnerable)
		{
			args.CancelBy(this);
			NotifyActivating();
		}
	}
}
