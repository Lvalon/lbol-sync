using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Stations;
using LBoL.Core.Units;

namespace LBoL.EntityLib.Exhibits.Common;

[UsedImplicitly]
public sealed class LinghunBaoshi : Exhibit
{
	public override string OverrideIconName
	{
		get
		{
			if (Counter != 0)
			{
				return Id + "Inactive";
			}
			return Id;
		}
	}

	public override bool ShowCounter => false;

	protected override void OnAdded(PlayerUnit player)
	{
		HandleGameRunEvent(GameRun.StationEntered, (StationEventArgs args) =>
		{
			if (args.Station.Type == StationType.Gap)
			{
				Counter = 0;
			}
		});
	}

	protected override void OnGain(PlayerUnit player)
	{
		GameRunController gameRun = GameRun;
		Counter = ((gameRun == null || gameRun.CurrentStation?.Type != StationType.Gap) ? 1 : 0);
	}

	protected override void OnEnterBattle()
	{
		ReactBattleEvent(Battle.Player.TurnStarted, OnPlayerTurnStarted);
	}

	private IEnumerable<BattleAction> OnPlayerTurnStarted(UnitEventArgs args)
	{
		if (Counter == 0)
		{
			NotifyActivating();
			yield return new GainManaAction(Mana);
			Counter = 1;
		}
		Blackout = true;
	}

	protected override void OnLeaveBattle()
	{
		Blackout = false;
	}
}
