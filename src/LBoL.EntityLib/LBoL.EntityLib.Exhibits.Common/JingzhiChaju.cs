using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Units;

namespace LBoL.EntityLib.Exhibits.Common;

[UsedImplicitly]
[ExhibitInfo(ExpireStageLevel = 3)]
public sealed class JingzhiChaju : Exhibit
{
	protected override void OnAdded(PlayerUnit player)
	{
		GameRun.DrinkTeaAdditionalHeal += Value1;
	}

	protected override void OnEnterBattle()
	{
		Blackout = true;
	}

	protected override void OnLeaveBattle()
	{
		Blackout = false;
	}

	protected override void OnRemoved(PlayerUnit player)
	{
		GameRun.DrinkTeaAdditionalHeal -= Value1;
	}
}
