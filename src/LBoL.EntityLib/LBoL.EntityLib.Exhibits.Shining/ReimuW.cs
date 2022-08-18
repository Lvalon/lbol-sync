using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;

namespace LBoL.EntityLib.Exhibits.Shining;

[UsedImplicitly]
public sealed class ReimuW : ShiningExhibit
{
	protected override void OnEnterBattle()
	{
		ReactBattleEvent(Battle.Player.TurnEnding, OnPlayerTurnEnding);
	}

	private IEnumerable<BattleAction> OnPlayerTurnEnding(UnitEventArgs args)
	{
		if (Battle.BattleMana != ManaGroup.Empty)
		{
			NotifyActivating();
			yield return new CastBlockShieldAction(Owner, 0, Value1);
		}
	}
}
