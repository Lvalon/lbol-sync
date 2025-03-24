using System.Collections.Generic;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Cards;
using LBoL.EntityLib.Exhibits.Shining;

namespace LBoL.EntityLib.Cards.Enemy;

public sealed class Riguang : Card
{
	protected override void OnEnterBattle(BattleController battle)
	{
		ReactBattleEvent(Battle.Player.TurnEnding, OnPlayerTurnEnding);
	}

	private IEnumerable<BattleAction> OnPlayerTurnEnding(UnitEventArgs args)
	{
		if (!Battle.BattleShouldEnd && Zone == CardZone.Hand)
		{
			if (Battle.Player.HasExhibit<KoishiB>())
			{
				NotifyActivating();
				Battle.Player.GetExhibit<KoishiB>().NotifyActivating();
			}
			else
			{
				NotifyActivating();
				yield return DamageSelfAction(Value1, "ESunnyCard");
			}
		}
	}
}
