using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Units;

namespace LBoL.EntityLib.Exhibits.Common;

[UsedImplicitly]
public sealed class Jiaobu : Exhibit
{
	protected override void OnGain(PlayerUnit player)
	{
		GameRun.UpgradeRandomCards(Value1, CardType.Defense);
	}

	protected override void OnEnterBattle()
	{
		Blackout = true;
	}
}
