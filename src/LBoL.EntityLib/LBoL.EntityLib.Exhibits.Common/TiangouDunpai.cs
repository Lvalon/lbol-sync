using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.StatusEffects;

namespace LBoL.EntityLib.Exhibits.Common;

[UsedImplicitly]
public sealed class TiangouDunpai : Exhibit
{
	protected override void OnEnterBattle()
	{
		HandleBattleEvent(Battle.Player.TurnStarting, (UnitEventArgs _) =>
		{
			Active = true;
		});
		ReactBattleEvent(Battle.CardUsed, OnCardUsed);
	}

	private IEnumerable<BattleAction> OnCardUsed(CardUsingEventArgs args)
	{
		if (Active && args.Card.CardType == CardType.Defense)
		{
			NotifyActivating();
			Active = false;
			yield return new ApplyStatusEffectAction<TempFirepower>(Battle.Player, Value1);
		}
	}

	protected override void OnLeaveBattle()
	{
		Active = false;
	}
}
