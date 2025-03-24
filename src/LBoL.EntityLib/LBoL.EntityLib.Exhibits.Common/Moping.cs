using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Stations;
using LBoL.Core.Units;

namespace LBoL.EntityLib.Exhibits.Common;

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
		Blackout = true;
	}

	protected override void OnLeaveBattle()
	{
		PlayerUnit owner = Owner;
		if (owner != null && owner.IsAlive && Counter > 0 && (Owner.Hp < Owner.MaxHp || Owner.Power < Owner.MaxPower))
		{
			int counter = Counter - 1;
			Counter = counter;
			NotifyActivating();
			GameRun.Heal(Value1);
			GameRun.GainPower(Value1);
		}
		Blackout = false;
	}
}
