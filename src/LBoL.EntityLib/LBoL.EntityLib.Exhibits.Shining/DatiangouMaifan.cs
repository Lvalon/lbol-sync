using JetBrains.Annotations;
using LBoL.Core.Units;

namespace LBoL.EntityLib.Exhibits.Shining;

[UsedImplicitly]
public sealed class DatiangouMaifan : ShiningExhibit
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
