using System.Collections;
using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Stations;
using LBoL.Core.Units;
using UnityEngine;

namespace LBoL.EntityLib.Exhibits.Adventure;

[UsedImplicitly]
public sealed class WaijieYanshuang : Exhibit
{
	private class YanshuangCommandHandler
	{
		private GameRunController _gameRun;

		public YanshuangCommandHandler(GameRunController gameRun)
		{
			_gameRun = gameRun;
		}

		[RuntimeCommand("trade", "")]
		[UsedImplicitly]
		public IEnumerator Trade()
		{
			WaijieYanshuang exhibit = _gameRun.Player.GetExhibit<WaijieYanshuang>();
			if (exhibit != null)
			{
				_gameRun.LoseExhibit(exhibit, triggerVisual: false, removeFromRecord: true);
			}
			else
			{
				Debug.LogError("[WaijieYanshuang] Player has no WaijieYanshuang");
			}
			yield return _gameRun.GainExhibitRunner(Library.CreateExhibit<JingjieGanzhiyi>(), triggerVisual: true, new VisualSourceData
			{
				SourceType = VisualSourceType.Vn
			});
		}
	}

	public override bool ShowCounter => false;

	protected override void OnAdded(PlayerUnit player)
	{
		if (player.HasExhibit<JingjieGanzhiyi>())
		{
			Counter++;
		}
		HandleGameRunEvent(GameRun.StationEntering, (StationEventArgs args) =>
		{
			if (args.Station is GapStation gapStation && Counter == 0)
			{
				int counter = Counter + 1;
				Counter = counter;
				gapStation.PostDialogs.Add(new StationDialogSource("YukariProvide", new YanshuangCommandHandler(GameRun)));
			}
		});
	}

	protected override void OnEnterBattle()
	{
		ReactBattleEvent(Battle.BattleEnding, OnBattleEnding);
	}

	private IEnumerable<BattleAction> OnBattleEnding(GameEventArgs args)
	{
		NotifyActivating();
		yield return new HealAction(Owner, Owner, Value1);
	}
}
