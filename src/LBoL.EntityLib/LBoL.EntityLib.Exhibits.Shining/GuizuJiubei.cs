using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.StatusEffects;

namespace LBoL.EntityLib.Exhibits.Shining;

[UsedImplicitly]
public sealed class GuizuJiubei : ShiningExhibit
{
	protected override void OnEnterBattle()
	{
		HandleBattleEvent(Battle.CardUsed, OnCardUsed);
		ReactBattleEvent(Owner.TurnStarting, OnTurnStarting);
	}

	private void OnCardUsed(CardUsingEventArgs args)
	{
		if (args.Card.CardType == CardType.Attack)
		{
			int counter = Counter + 1;
			Counter = counter;
		}
	}

	private IEnumerable<BattleAction> OnTurnStarting(UnitEventArgs args)
	{
		if (Counter > 0)
		{
			NotifyActivating();
			yield return new ApplyStatusEffectAction<TempFirepower>(Owner, Counter);
			Counter = 0;
		}
	}

	protected override void OnLeaveBattle()
	{
		Counter = 0;
	}
}
