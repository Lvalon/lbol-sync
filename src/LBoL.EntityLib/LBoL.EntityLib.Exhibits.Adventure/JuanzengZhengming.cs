using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Units;

namespace LBoL.EntityLib.Exhibits.Adventure;

[UsedImplicitly]
public sealed class JuanzengZhengming : Exhibit
{
	protected override void OnGain(PlayerUnit player)
	{
		player.Us.MaxPowerLevel += Value1;
	}
}
