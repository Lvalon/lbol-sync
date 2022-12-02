using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;

namespace LBoL.EntityLib.Cards.Neutral.TwoColor;

[UsedImplicitly]
public sealed class KanakoWalk : Card
{
	private bool IsActived { get; set; }

	protected override void OnEnterBattle(BattleController battle)
	{
		HandleBattleEvent(battle.Player.TurnStarted, (UnitEventArgs _) =>
		{
			IsActived = false;
		});
		HandleBattleEvent(Battle.ManaLosing, OnManaLosing);
	}

	private void OnManaLosing(ManaEventArgs args)
	{
		if (IsActived && args.Cause == ActionCause.TurnEnd)
		{
			args.Value -= args.Value;
			args.AddModifier(this);
		}
	}

	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		for (int i = 0; i < Value1; i++)
		{
			DrawCardAction draw = new DrawCardAction();
			yield return draw;
			if (!draw.IsCanceled && (draw.Args.Card.CardType == CardType.Misfortune || draw.Args.Card.CardType == CardType.Status))
			{
				yield return new ExileCardAction(draw.Args.Card);
			}
		}
		IsActived = true;
		foreach (Card item in Battle.HandZone)
		{
			item.IsTempRetain = true;
		}
		yield return new RequestEndPlayerTurnAction();
	}
}
