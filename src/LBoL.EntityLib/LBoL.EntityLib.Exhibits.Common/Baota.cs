using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.GapOptions;
using LBoL.Core.Stations;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;

namespace LBoL.EntityLib.Exhibits.Common;

[UsedImplicitly]
[ExhibitInfo(ExpireStageLevel = 3)]
public sealed class Baota : Exhibit
{
	protected override void OnEnterBattle()
	{
		ReactBattleEvent(Battle.BattleStarted, OnBattleStarted);
		HandleBattleEvent(Battle.Player.TurnStarted, (UnitEventArgs _) =>
		{
			Blackout = true;
		});
	}

	protected override void OnLeaveBattle()
	{
		Blackout = false;
	}

	private IEnumerable<BattleAction> OnBattleStarted(GameEventArgs args)
	{
		if (Counter > 0)
		{
			NotifyActivating();
			ManaGroup value = Mana * Counter;
			yield return new GainManaAction(value);
			yield return new ApplyStatusEffectAction<Firepower>(Owner, Counter);
		}
	}

	protected override void OnAdded(PlayerUnit player)
	{
		HandleGameRunEvent(GameRun.GapOptionsGenerating, (StationEventArgs args) =>
		{
			if (Counter < Value1)
			{
				((GapStation)args.Station).GapOptions.Add(Library.CreateGapOption<UpgradeBaota>());
			}
		});
	}

	public void GapOption()
	{
		int counter = Counter + 1;
		Counter = counter;
		NotifyActivating();
	}
}
