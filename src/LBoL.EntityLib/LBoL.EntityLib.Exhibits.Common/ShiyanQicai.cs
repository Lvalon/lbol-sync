using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;

namespace LBoL.EntityLib.Exhibits.Common;

[UsedImplicitly]
public sealed class ShiyanQicai : Exhibit
{
	protected override void OnEnterBattle()
	{
		ReactBattleEvent(Battle.Reshuffled, OnReshuffled);
	}

	private IEnumerable<BattleAction> OnReshuffled(GameEventArgs args)
	{
		NotifyActivating();
		yield return new GainManaAction(Mana);
	}
}
