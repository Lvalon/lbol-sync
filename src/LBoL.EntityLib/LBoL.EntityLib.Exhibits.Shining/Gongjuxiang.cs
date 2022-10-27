using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;
using LBoL.Core.Stations;
using LBoL.Core.Units;

namespace LBoL.EntityLib.Exhibits.Shining;

[UsedImplicitly]
public sealed class Gongjuxiang : ShiningExhibit
{
	protected override void OnEnterBattle()
	{
		ReactBattleEvent(Battle.CardUsed, OnCardUsed);
		HandleBattleEvent(Battle.BattleEnded, OnBattleEnded);
	}

	protected override void OnAdded(PlayerUnit player)
	{
		HandleGameRunEvent(GameRun.StationRewardGenerating, (StationEventArgs args) =>
		{
			Station station = args.Station;
			if (Counter == 0)
			{
				NotifyActivating();
				Card card = station.Stage.GetShopToolCards(1)[0];
				station.Rewards.Add(StationReward.CreateToolCard(card));
			}
		});
	}

	private IEnumerable<BattleAction> OnCardUsed(CardUsingEventArgs args)
	{
		if (args.Card.CardType == CardType.Tool)
		{
			NotifyActivating();
			yield return new GainManaAction(Mana);
		}
	}

	private void OnBattleEnded(GameEventArgs args)
	{
		Counter = (Counter + 1) % Value1;
		if (Counter == 0)
		{
			NotifyActivating();
		}
	}
}
