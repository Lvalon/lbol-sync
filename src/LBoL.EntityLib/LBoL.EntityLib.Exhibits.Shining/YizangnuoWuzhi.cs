using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Base.Extensions;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Stations;
using LBoL.Core.Units;

namespace LBoL.EntityLib.Exhibits.Shining;

[UsedImplicitly]
[ExhibitInfo(ExpireStageLevel = 2)]
public sealed class YizangnuoWuzhi : ShiningExhibit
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
		ReactBattleEvent(Owner.TurnStarted, OnOwnerTurnStarted);
	}

	private IEnumerable<BattleAction> OnOwnerTurnStarted(UnitEventArgs args)
	{
		NotifyActivating();
		ManaGroup value = ManaGroup.Single(ManaColors.Colors.Sample(GameRun.BattleRng));
		yield return new GainManaAction(value);
	}
}
