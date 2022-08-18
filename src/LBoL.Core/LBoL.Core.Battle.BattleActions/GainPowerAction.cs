namespace LBoL.Core.Battle.BattleActions;

public sealed class GainPowerAction : SimpleEventBattleAction<PowerEventArgs>
{
	public GainPowerAction(int power)
	{
		Args = new PowerEventArgs
		{
			Power = power
		};
	}

	protected override void PreEventPhase()
	{
	}

	protected override void MainPhase()
	{
		int num = Battle.GameRun.InternalGainPower(Args.Power);
		if (num != Args.Power)
		{
			Args.Power = num;
			Args.IsModified = true;
		}
	}

	protected override void PostEventPhase()
	{
		Trigger(Battle.Player.PowerGained);
	}
}
