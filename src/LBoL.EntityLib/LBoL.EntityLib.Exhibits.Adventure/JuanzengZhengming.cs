using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Units;

namespace LBoL.EntityLib.Exhibits.Adventure;

[UsedImplicitly]
public sealed class JuanzengZhengming : Exhibit
{
	protected override void OnGain(PlayerUnit player)
	{
		GameRun.GainPower(Value2);
	}

	protected override void OnAdded(PlayerUnit player)
	{
		player.Us.MaxPowerLevel += Value1;
		player.Us.UsRepeatableType = UsRepeatableType.FreeToUse;
	}
}
