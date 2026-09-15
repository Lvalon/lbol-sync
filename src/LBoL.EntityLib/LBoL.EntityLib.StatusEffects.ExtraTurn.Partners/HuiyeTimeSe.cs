using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;
using LBoL.Core.Units;
using UnityEngine;

namespace LBoL.EntityLib.StatusEffects.ExtraTurn.Partners;

[UsedImplicitly]
public sealed class HuiyeTimeSe : ExtraTurnPartner
{
	public override string PreventCardUsageMessage => "ErrorChat.CardHuiye".LocalizeWithChar(GameRun);

	protected override void OnAdded(Unit unit)
	{
		if (!(unit is PlayerUnit))
		{
			Debug.LogWarning(DebugName + " should not apply to non-player unit.");
			React(new RemoveStatusEffectAction(this));
			return;
		}
		Count = Limit;
		ThisTurnActivating = false;
		ShowCount = false;
		HandleOwnerEvent(Battle.Player.TurnStarting, (UnitEventArgs _) =>
		{
			if (Battle.Player.IsExtraTurn && !Battle.Player.IsSuperExtraTurn && Battle.Player.GetStatusEffectExtend<ExtraTurnPartner>() == this)
			{
				ThisTurnActivating = true;
				ShowCount = true;
				Highlight = true;
			}
		});
		HandleOwnerEvent(Battle.CardUsed, OnCardUsed);
		ReactOwnerEvent(Battle.Player.TurnEnded, OnPlayerTurnEnded);
	}

	private void OnCardUsed(CardUsingEventArgs args)
	{
		if (ThisTurnActivating)
		{
			Count = Limit - Battle.TurnCardUsageHistory.Count;
		}
	}

	public override bool ShouldPreventCardUsage(Card card)
	{
		if (ThisTurnActivating)
		{
			return Count <= 0;
		}
		return false;
	}

	private IEnumerable<BattleAction> OnPlayerTurnEnded(UnitEventArgs args)
	{
		if (ThisTurnActivating)
		{
			yield return new RemoveStatusEffectAction(this);
		}
	}
}
