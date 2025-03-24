using System.Collections.Generic;
using LBoL.Base.Extensions;
using LBoL.Core.Units;

namespace LBoL.Core.Battle.BattleActions;

public sealed class HealAction : EventBattleAction<HealEventArgs>
{
	public float WaitTime { get; }

	public HealAction(Unit source, Unit target, int amount, HealType type = HealType.Normal, float waitTime = 0.2f)
	{
		Args = new HealEventArgs
		{
			Source = source,
			Target = target,
			Amount = amount,
			HealType = type
		};
		WaitTime = waitTime;
	}

	internal override IEnumerable<Phase> GetPhases()
	{
		Args.ActionSource = Source;
		yield return CreateEventPhase("HealingGiving", Args, Args.Source.HealingGiving);
		yield return CreateEventPhase("HealingReceiving", Args, Args.Target.HealingReceiving);
		yield return CreatePhase("Main", () =>
		{
			if (!Args.IsCanceled)
			{
				Args.Amount = Args.Amount.Round();
				Args.Amount = Battle.Heal(Args.Target, Args.Amount.ToInt());
				Args.IsModified = true;
			}
		}, hasViewer: true);
		yield return CreateEventPhase("HealingGiven", Args, Args.Source.HealingGiven);
		yield return CreateEventPhase("HealingReceived", Args, Args.Target.HealingReceived);
	}
}
