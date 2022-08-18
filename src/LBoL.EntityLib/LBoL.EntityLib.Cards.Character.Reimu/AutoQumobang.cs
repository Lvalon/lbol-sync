using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;

namespace LBoL.EntityLib.Cards.Character.Reimu;

[UsedImplicitly]
public sealed class AutoQumobang : Card
{
	protected override void OnEnterBattle(BattleController battle)
	{
		DeltaValue2 = 0;
		ReactBattleEvent(Battle.Player.TurnStarting, OnPlayerTurnStarting);
	}

	private IEnumerable<BattleAction> OnPlayerTurnStarting(UnitEventArgs args)
	{
		if (Zone == CardZone.Hand)
		{
			NotifyActivating();
			yield return new DrawManyCardAction(Value1);
			int deltaValue = DeltaValue2 - 1;
			DeltaValue2 = deltaValue;
			if (Value2 <= 0)
			{
				DeltaValue2 = 0;
				yield return new ExileCardAction(this);
			}
		}
	}
}
