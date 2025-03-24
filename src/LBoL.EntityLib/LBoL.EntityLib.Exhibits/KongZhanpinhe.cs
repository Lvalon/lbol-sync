using LBoL.Core;
using LBoL.Core.Units;

namespace LBoL.EntityLib.Exhibits;

public sealed class KongZhanpinhe : Exhibit
{
	protected override void OnGain(PlayerUnit player)
	{
		IsPermanentBlackout = true;
		Blackout = true;
	}
}
