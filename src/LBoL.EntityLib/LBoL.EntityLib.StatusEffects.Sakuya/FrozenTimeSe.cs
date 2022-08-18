using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;

namespace LBoL.EntityLib.StatusEffects.Sakuya;

[UsedImplicitly]
public sealed class FrozenTimeSe : StatusEffect
{
	[UsedImplicitly]
	public ManaGroup ManaC => ManaGroup.Colorlesses(1);

	protected override void OnAdded(Unit unit)
	{
		HandleOwnerEvent(Battle.ManaLosing, OnManaLosing);
	}

	private void OnManaLosing(ManaEventArgs args)
	{
		if (args.Cause == ActionCause.TurnEnd && args.Value.HasColor(ManaColor.Colorless))
		{
			NotifyActivating();
			ManaGroup value = args.Value;
			value.Colorless = 0;
			args.Value = value;
		}
	}
}
