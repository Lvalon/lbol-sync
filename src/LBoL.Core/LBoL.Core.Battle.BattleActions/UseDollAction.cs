using System.Collections.Generic;
using LBoL.Core.Units;

namespace LBoL.Core.Battle.BattleActions;

public sealed class UseDollAction : BattleAction
{
	public DollUsingEventArgs Args { get; }

	public override bool IsModified => Args.IsModified;

	public override string[] Modifiers => Args.Modifiers;

	public override bool IsCanceled => Args.IsCanceled;

	public override CancelCause CancelCause => Args.CancelCause;

	public UseDollAction(Doll doll, UnitSelector selector)
	{
		Args = new DollUsingEventArgs
		{
			Doll = doll,
			Selector = selector,
			ConsumingMagic = doll.MagicCost
		};
	}

	public UseDollAction(Doll doll, UnitSelector selector, int consumingMagic)
	{
		Args = new DollUsingEventArgs
		{
			Doll = doll,
			Selector = selector,
			ConsumingMagic = consumingMagic
		};
	}

	public override BattleAction SetCause(ActionCause cause)
	{
		base.SetCause(cause);
		Args.Cause = cause;
		return this;
	}

	public override BattleAction SetSource(GameEntity source)
	{
		base.SetSource(source);
		Args.ActionSource = Source;
		return this;
	}

	public override void ClearModifiers()
	{
		Args.ClearModifiers();
	}

	internal override IEnumerable<Phase> GetPhases()
	{
		yield return CreateEventPhase("DollUsing", Args, Battle.DollUsing);
		yield return CreatePhase("DollUsing", () =>
		{
			Args.CanCancel = false;
			Battle.React(new ConsumeMagicAction(Args.Doll), Args.Doll, ActionCause.Doll);
		});
		List<DamageAction> damageActions = new List<DamageAction>();
		yield return CreatePhase("DollAction", () =>
		{
			Battle.React(new Reactor(Args.Doll.GetActions(Args.Selector, damageActions)), Args.Doll, ActionCause.Doll);
		});
		if (damageActions.Count > 0)
		{
			yield return CreatePhase("Statistics", () =>
			{
				Battle.React(new StatisticalTotalDamageAction(damageActions), Args.Doll, ActionCause.Doll);
			});
		}
		yield return CreateEventPhase("DollUsed", Args, Battle.DollUsed);
	}

	public override string ExportDebugDetails()
	{
		return Args.ExportDebugDetails();
	}
}
