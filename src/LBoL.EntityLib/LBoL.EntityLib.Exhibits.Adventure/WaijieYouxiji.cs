using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Units;

namespace LBoL.EntityLib.Exhibits.Adventure;

[UsedImplicitly]
public sealed class WaijieYouxiji : Exhibit
{
	protected override void OnLeaveBattle()
	{
		PlayerUnit owner = Owner;
		if (owner != null && owner.IsAlive)
		{
			NotifyActivating();
			GameRun.GainPower(Value1, triggerVisual: true);
		}
	}
}
