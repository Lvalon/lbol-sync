using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Attributes;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;

namespace LBoL.EntityLib.StatusEffects.Sakuya;

[UsedImplicitly]
public sealed class MoonTimerSe : StatusEffect
{
	private bool trigger;

	[UsedImplicitly]
	public ManaGroup ManaC => ManaGroup.Colorlesses(1);

	[LocalizeProperty(IsDecorated = true)]
	[UsedImplicitly]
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
		HandleOwnerEvent(Battle.ManaGaining, OnManaGaining);
		ReactOwnerEvent(Battle.Player.TurnEnded, OnTurnEnded);
	}

	private void OnTurnStarting(UnitEventArgs args)
	{
		if (GameRun.Player.IsExtraTurn)
		{
			trigger = true;
			NotifyChanged();
		}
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

	private void OnManaGaining(ManaEventArgs args)
	{
		if (trigger)
		{
			NotifyActivating();
			ManaGroup value = ManaGroup.Colorlesses(args.Value.Total);
			args.Value = value;
		}
	}
}
