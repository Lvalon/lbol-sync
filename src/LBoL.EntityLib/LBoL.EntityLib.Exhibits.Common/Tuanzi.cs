using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Units;

namespace LBoL.EntityLib.Exhibits.Common;

[UsedImplicitly]
public sealed class Tuanzi : Exhibit
{
	protected override void OnLeaveBattle()
	{
		PlayerUnit owner = Owner;
		if (owner != null && owner.IsAlive)
		{
			NotifyActivating();
			GameRun.Heal(Value1);
			GameRun.GainPower(Value2);
		}
	}
}
