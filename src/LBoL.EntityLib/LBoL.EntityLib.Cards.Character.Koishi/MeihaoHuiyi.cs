using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using LBoL.Base.Extensions;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;

namespace LBoL.EntityLib.Cards.Character.Koishi;

[UsedImplicitly]
public sealed class MeihaoHuiyi : Card
{
	protected override void OnEnterBattle(BattleController battle)
	{
		ReactBattleEvent(Battle.CardUsed, OnCardUsed);
	}

	private IEnumerable<BattleAction> OnCardUsed(CardUsingEventArgs args)
	{
		if (Zone != CardZone.Hand)
		{
			yield break;
		}
		int num = Battle.HandZone.IndexOf(this);
		int handIndexWhenPlaying = args.Card.HandIndexWhenPlaying;
		if (num == handIndexWhenPlaying || num == handIndexWhenPlaying - 1)
		{
			yield return new CastBlockShieldAction(Battle.Player, Battle.Player, Block.Block, 0, BlockShieldType.Direct, cast: false);
			(from c in Battle.EnumerateAllCards()
				where c.Zone != CardZone.Exile
				where c.CanUpgradeAndPositive
				select c).Sample(Battle.GameRun.BattleRng).Upgrade();
			NotifyActivating();
		}
	}
}
