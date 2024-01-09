using System.Collections.Generic;
using LBoL.Core;

namespace LBoL.Presentation.Units;

public class GunHitArgs
{
	public bool SourceIsPlayer { get; }

	public IList<(UnitView target, DamageInfo damageInfo)> Pairs { get; }

	public string GunName { get; }

	public GunHitArgs(bool sourceIsPlayer, IList<(UnitView target, DamageInfo damageInfo)> pairs, string gunName)
	{
		SourceIsPlayer = sourceIsPlayer;
		Pairs = pairs;
		GunName = gunName;
	}
}
