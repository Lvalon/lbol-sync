using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;

namespace LBoL.EntityLib.StatusEffects.Neutral.TwoColor;

[UsedImplicitly]
public sealed class HuiyeTimeSe : StatusEffect
{
	private int _removeCount;

	public override string PreventCardUsageMessage => "ErrorChat.CardHuiye".Localize();

	protected override void OnAdded(Unit unit)
	{
		_removeCount = 0;
		Count = Limit;
		HandleOwnerEvent(Battle.Player.TurnStarting, (UnitEventArgs _) =>
		{
			Count = Limit;
		});
		HandleOwnerEvent(Battle.CardUsed, OnCardUsed);
		ReactOwnerEvent(Battle.Player.TurnEnded, OnPlayerTurnEnded);
	}

	private void OnCardUsed(CardUsingEventArgs args)
	{
		Count = Limit - Battle.TurnCardUsageHistory.Count;
	}

	public override bool ShouldPreventCardUsage(Card card)
	{
		return Count <= 0;
	}

	public override bool Stack(StatusEffect other)
	{
		_removeCount = 0;
		Count = Limit;
		return base.Stack(other);
	}

	private IEnumerable<BattleAction> OnPlayerTurnEnded(UnitEventArgs args)
	{
		_removeCount++;
		if (_removeCount >= 2)
		{
			yield return new RemoveStatusEffectAction(this);
		}
	}
}
