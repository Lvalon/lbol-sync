using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;

namespace LBoL.EntityLib.StatusEffects.Basic;

[UsedImplicitly]
public sealed class ForbidTurnStartDraw : StatusEffect
{
	protected override void OnAdded(Unit unit)
	{
		HandleOwnerEvent(Battle.Predraw, (CardEventArgs args) =>
		{
			if (args.Cause == ActionCause.TurnStart)
			{
				NotifyActivating();
				args.CancelBy(this);
			}
		});
	}
}
