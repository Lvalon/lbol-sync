using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Units;

namespace LBoL.EntityLib.Exhibits.Common;

[UsedImplicitly]
public sealed class Cookie : Exhibit
{
	protected override void OnGain(PlayerUnit player)
	{
		GameRun.GainMaxHp(Value1);
		GameRun.HealToMaxHp(triggerVisual: true, "Cookie");
	}

	protected override void OnEnterBattle()
	{
		Blackout = true;
	}
}
