using LBoL.Core;
using LBoL.Core.Units;

namespace LBoL.EntityLib.Exhibits;

public sealed class KongZhanpinhe : Exhibit
{
	protected override void OnGain(PlayerUnit player)
	{
		Blackout = true;
	}

	protected override void OnEnterBattle()
	{
		Blackout = true;
	}
}
