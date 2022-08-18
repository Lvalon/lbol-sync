using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Attributes;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;

namespace LBoL.EntityLib.StatusEffects.Sakuya;

[UsedImplicitly]
public sealed class PrivateVisionSe : StatusEffect
{
	private bool trigger;

	[UsedImplicitly]
	[LocalizeProperty(IsDecorated = true)]
	private string ExtraDescription { get; set; }

	protected override string GetBaseDescription()
	{
		if (!trigger)
		{
			return base.GetBaseDescription();
		}
		return ExtraDescription;
	}

	protected override void OnAdded(Unit unit)
	{
		HandleOwnerEvent(Battle.Player.TurnStarting, OnTurnStarting);
		HandleOwnerEvent(Battle.Player.BlockShieldGaining, OnBlockShieldGaining);
		ReactOwnerEvent(Battle.Player.TurnEnded, OnTurnEnded);
	}

	private void OnTurnStarting(UnitEventArgs args)
	{
		trigger = true;
		GetBaseDescription();
	}

	private IEnumerable<BattleAction> OnTurnEnded(UnitEventArgs args)
	{
		if (trigger)
		{
			Level--;
		}
		if (Level == 0)
		{
			yield return new RemoveStatusEffectAction(this);
		}
	}

	private void OnBlockShieldGaining(BlockShieldEventArgs args)
	{
		if (trigger)
		{
			NotifyActivating();
			args.CancelBy(this);
		}
	}
}
