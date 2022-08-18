using System.Collections.Generic;

namespace LBoL.Core.Battle.BattleActions;

public sealed class ConsumePowerAction : EventBattleAction<PowerEventArgs>
{
	public ConsumePowerAction(int power)
	{
		Args = new PowerEventArgs
		{
			Power = power,
			CanCancel = false
		};
	}

	internal override IEnumerable<Phase> GetPhases()
	{
		yield return CreatePhase("Main", () =>
		{
			Battle.GameRun.InternalConsumePower(Args.Power);
		}, hasViewer: true);
	}
}
