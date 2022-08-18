namespace LBoL.Core.Battle.BattleActions;

public sealed class LosePowerAction : SimpleEventBattleAction<PowerEventArgs>
{
	public LosePowerAction(int power)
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
		int num = Battle.GameRun.InternalLosePower(Args.Power);
		if (num != Args.Power)
		{
			Args.Power = num;
			Args.IsModified = true;
		}
	}

	protected override void PostEventPhase()
	{
		Trigger(Battle.Player.PowerLost);
	}
}
