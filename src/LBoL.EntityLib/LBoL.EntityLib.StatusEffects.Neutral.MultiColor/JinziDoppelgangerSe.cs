using System;
using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;

namespace LBoL.EntityLib.StatusEffects.Neutral.MultiColor;

[UsedImplicitly]
public sealed class JinziDoppelgangerSe : StatusEffect
{
	protected override void OnAdded(Unit unit)
	{
		HandleOwnerEvent(Battle.Player.TurnStarting, (UnitEventArgs _) =>
		{
			Count = Level;
			Highlight = true;
		});
		ReactOwnerEvent(Battle.CardUsing, OnCardUsing);
		HandleOwnerEvent(Battle.CardUsed, OnCardUsed);
	}

	private IEnumerable<BattleAction> OnCardUsing(CardUsingEventArgs args)
	{
		if (Count > 0)
		{
			NotifyActivating();
			yield return PerformAction.Sfx("二重身回合开始");
			yield return PerformAction.Effect(Battle.Player, "JinziMirror");
			args.PlayTwice = true;
			args.AddModifier(this);
		}
	}

	private void OnCardUsed(CardUsingEventArgs args)
	{
		int count = Battle.TurnCardUsageHistory.Count;
		Count = Math.Max(0, Level - count);
		if (count == 0)
		{
			Highlight = false;
		}
	}
}
