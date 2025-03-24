using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.EntityLib.Dolls;

namespace LBoL.EntityLib.Exhibits.Shining;

[UsedImplicitly]
public sealed class AliceU : ShiningExhibit
{
	protected override void OnEnterBattle()
	{
		ReactBattleEvent(Battle.BattleStarted, OnBattleStarted);
	}

	private IEnumerable<BattleAction> OnBattleStarted(GameEventArgs args)
	{
		if (Owner.DollSlotCount == 0)
		{
			yield return new AddDollSlotAction(1);
		}
		yield return new AddDollAction(Library.CreateDoll<Shanghai>());
		Blackout = true;
	}
}
