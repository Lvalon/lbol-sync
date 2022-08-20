using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;
using LBoL.Core.Stations;
using LBoL.Core.Units;
using LBoL.EntityLib.Cards.Neutral.NoColor;

namespace LBoL.EntityLib.Exhibits.Adventure;

[UsedImplicitly]
public sealed class YizangnuoWuzhi : Exhibit
{
	protected override void OnAdded(PlayerUnit player)
	{
		HandleGameRunEvent(GameRun.StationRewardGenerating, (StationEventArgs args) =>
		{
			Station station = args.Station;
			if (station is EliteEnemyStation)
			{
				NotifyActivating();
				station.Rewards.Add(StationReward.CreateExhibit(station.Stage.GetEliteEnemyExhibit()));
			}
		});
	}

	protected override void OnEnterBattle()
	{
		ReactBattleEvent(Battle.Player.TurnStarted, OnPlayerTurnStarted);
	}

	private IEnumerable<BattleAction> OnPlayerTurnStarted(GameEventArgs args)
	{
		if (Battle.Player.TurnCounter == 1)
		{
			NotifyActivating();
			List<Card> list = new List<Card>();
			list.AddRange(Library.CreateCards<PManaCard>(Value1));
			yield return new AddCardsToHandAction(list);
		}
	}
}
