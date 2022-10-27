using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.StatusEffects;

namespace LBoL.EntityLib.Exhibits.Shining;

[UsedImplicitly]
public sealed class MarisaR : ShiningExhibit
{
	protected override void OnEnterBattle()
	{
		ReactBattleEvent(Battle.CardUsed, OnCardUsed);
	}

	private IEnumerable<BattleAction> OnCardUsed(CardUsingEventArgs args)
	{
		if (args.Card.CardType == CardType.Attack && (args.ConsumingMana.Red > 0 || args.ConsumingMana.Philosophy > 0))
		{
			NotifyActivating();
			yield return new ApplyStatusEffectAction<Charging>(Owner, Value1);
		}
	}
}
