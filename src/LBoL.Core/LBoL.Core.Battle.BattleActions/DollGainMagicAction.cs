using System.Collections.Generic;
using LBoL.Core.Units;

namespace LBoL.Core.Battle.BattleActions;

public sealed class DollGainMagicAction : EventBattleAction<DollMagicEventArgs>
{
	public DollGainMagicAction(Doll doll, int magic)
	{
		Args = new DollMagicEventArgs
		{
			Doll = doll,
			Magic = magic
		};
	}

	internal override IEnumerable<Phase> GetPhases()
	{
		yield return CreatePhase("DollAction", () =>
		{
			Doll doll = Args.Doll;
			if (doll.HasMagic)
			{
				doll.Magic += Args.Magic;
			}
			while (!Battle.BattleShouldEnd && doll.Magic >= doll.ActiveMagic)
			{
				doll.Magic -= doll.ActiveMagic;
				Battle.React(new TriggerDollActiveAction(doll, remove: false), doll, ActionCause.Doll);
			}
		});
	}
}
