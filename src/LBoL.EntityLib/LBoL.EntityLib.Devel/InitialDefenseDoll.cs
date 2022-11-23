using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.EntityLib.Dolls;
using LBoL.EntityLib.Exhibits;

namespace LBoL.EntityLib.Devel;

[UsedImplicitly]
public sealed class InitialDefenseDoll : ShiningExhibit
{
	protected override void OnEnterBattle()
	{
		ReactBattleEvent(Battle.BattleStarted, OnBattleStarted);
	}

	private IEnumerable<BattleAction> OnBattleStarted(GameEventArgs args)
	{
		if (Owner.DollSlotCount == 0)
		{
			yield return new CreateDollSlotAction(1);
		}
		yield return new CreateDollAction(Library.CreateDoll<DefenseDoll>());
	}
}
