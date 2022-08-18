using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Stations;
using LBoL.Core.Units;

namespace LBoL.EntityLib.Exhibits.Shop;

[UsedImplicitly]
public sealed class Moping : Exhibit
{
	public override string OverrideIconName
	{
		get
		{
			if (Counter != 3)
			{
				return Id + Counter;
			}
			return Id;
		}
	}

	protected override void OnAdded(PlayerUnit player)
	{
		HandleGameRunEvent(GameRun.StationEntered, (StationEventArgs arg) =>
		{
			if (arg.Station.Type == StationType.Gap)
			{
				Counter = Config.InitialCounter.GetValueOrDefault();
				NotifyActivating();
			}
		});
	}

	protected override void OnEnterBattle()
	{
		if (Battle.EnemyGroup.EnemyType != EnemyType.Boss)
		{
			ReactBattleEvent(Battle.BattleEnded, OnBattleEnded);
		}
	}

	private IEnumerable<BattleAction> OnBattleEnded(GameEventArgs args)
	{
		if (Counter > 0 && (Battle.Player.Hp < Battle.Player.MaxHp || Battle.Player.Power < Battle.Player.MaxPower))
		{
			int counter = Counter - 1;
			Counter = counter;
			NotifyActivating();
			yield return new HealAction(Battle.Player, Battle.Player, Value1);
			yield return new GainPowerAction(Value1);
		}
	}
}
