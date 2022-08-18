using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Units;

namespace LBoL.EntityLib.Exhibits.Uncommon;

[UsedImplicitly]
public sealed class ChaojiMogu : Exhibit
{
	protected override void OnGain(PlayerUnit player)
	{
		GameRun.GainPower(Value1);
	}
}
