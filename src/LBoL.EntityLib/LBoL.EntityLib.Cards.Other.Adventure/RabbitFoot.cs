using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;

namespace LBoL.EntityLib.Cards.Other.Adventure;

[UsedImplicitly]
public sealed class RabbitFoot : Card
{
	protected override void OnEnterBattle(BattleController battle)
	{
		ReactBattleEvent(Battle.BattleEnding, OnBattleEnding);
	}

	private IEnumerable<BattleAction> OnBattleEnding(GameEventArgs args)
	{
		switch (Zone)
		{
		case CardZone.Hand:
			yield return new GainMoneyAction(Value1);
			break;
		case CardZone.Draw:
			yield return new GainMoneyAction(Value1, SpecialSourceType.DrawZone);
			break;
		case CardZone.Discard:
			yield return new GainMoneyAction(Value1, SpecialSourceType.DisCardZone);
			break;
		}
	}
}
