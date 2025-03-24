using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;

namespace LBoL.EntityLib.Exhibits.Common;

[UsedImplicitly]
[ExhibitInfo(ExpireStageLevel = 3, ExpireStationLevel = 9)]
public sealed class TiangouYuyi : Exhibit, IMapModeOverrider
{
	public GameRunMapMode? MapMode
	{
		get
		{
			if (Counter <= 0)
			{
				return null;
			}
			return GameRunMapMode.Crossing;
		}
	}

	protected override void OnAdded(PlayerUnit player)
	{
		GameRun.AddMapModeOverrider(this);
	}

	protected override void OnRemoved(PlayerUnit player)
	{
		GameRun.RemoveMapModeOverrider(this);
	}

	protected override void OnEnterBattle()
	{
		ReactBattleEvent(Battle.Player.TurnStarted, OnPlayerTurnStarted);
	}

	protected override void OnLeaveBattle()
	{
		Blackout = false;
	}

	private IEnumerable<BattleAction> OnPlayerTurnStarted(GameEventArgs args)
	{
		if (Battle.Player.TurnCounter == 1)
		{
			NotifyActivating();
			yield return new ApplyStatusEffectAction<Graze>(Owner, Value1);
			Blackout = true;
		}
	}

	public void OnEnteredWithMode()
	{
		int counter = Counter - 1;
		Counter = counter;
		NotifyActivating();
		NotifyChanged();
	}
}
