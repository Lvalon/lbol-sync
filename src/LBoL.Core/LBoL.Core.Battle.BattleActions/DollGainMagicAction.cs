using System;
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
				doll.Magic = Math.Clamp(doll.Magic + Args.Magic, 0, doll.MaxMagic);
			}
		});
	}
}
