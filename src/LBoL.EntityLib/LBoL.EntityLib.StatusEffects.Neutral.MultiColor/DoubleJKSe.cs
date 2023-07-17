using System.Collections.Generic;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;

namespace LBoL.EntityLib.StatusEffects.Neutral.MultiColor;

public sealed class DoubleJKSe : StatusEffect
{
	public override string PreventCardUsageMessage => "ErrorChat.CardHuiye".Localize();

	protected override void OnAdded(Unit unit)
	{
		Count = Limit;
		HandleOwnerEvent(Battle.Player.TurnStarting, (UnitEventArgs _) =>
		{
			Count = Limit;
		});
		HandleOwnerEvent(Battle.CardUsed, OnCardUsed);
		ReactOwnerEvent(Battle.Player.TurnEnding, OnPlayerTurnEnding);
	}

	private void OnCardUsed(CardUsingEventArgs args)
	{
		Count = Limit - Battle.TurnCardUsageHistory.Count;
	}

	public override bool ShouldPreventCardUsage(Card card)
	{
		return Count <= 0;
	}

	private IEnumerable<BattleAction> OnPlayerTurnEnding(UnitEventArgs args)
	{
		if (!Battle.Player.IsExtraTurn)
		{
			yield return new ApplyStatusEffectAction<ExtraTurn>(Battle.Player, 1);
			yield return new ApplyStatusEffectAction<TurnStartDontLoseBlock>(Battle.Player, 1);
		}
	}
}
