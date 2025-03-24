using System.Linq;
using LBoL.Core.Units;

namespace LBoL.Core;

public class DamageDealingEventArgs : GameEventArgs
{
	public Unit Source { get; internal set; }

	public Unit[] Targets { get; internal set; }

	public string GunName { get; internal set; }

	public DamageInfo DamageInfo { get; set; }

	protected override string GetBaseDebugString()
	{
		Unit[] targets = Targets;
		if (targets == null || targets.Length != 1)
		{
			return string.Format("{0} --- {1} --> [{2}]", GameEventArgs.DebugString(Source), DamageInfo, string.Join(", ", Targets.Select(GameEventArgs.DebugString)));
		}
		return $"{GameEventArgs.DebugString(Source)} --- {DamageInfo} --> {GameEventArgs.DebugString(Targets[0])}";
	}
}
