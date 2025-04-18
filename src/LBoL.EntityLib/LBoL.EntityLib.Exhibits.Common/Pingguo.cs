using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Units;

namespace LBoL.EntityLib.Exhibits.Common;

[UsedImplicitly]
public sealed class Pingguo : Exhibit
{
	protected override void OnGain(PlayerUnit player)
	{
		GameRun.GainMaxHp(Value1);
	}

	protected override void OnEnterBattle()
	{
		Blackout = true;
	}
}
