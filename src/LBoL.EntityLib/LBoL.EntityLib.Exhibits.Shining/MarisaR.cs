using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.StatusEffects;

namespace LBoL.EntityLib.Exhibits.Shining;

[UsedImplicitly]
public sealed class MarisaR : ShiningExhibit
{
	protected override void OnEnterBattle()
	{
		ReactBattleEvent(Battle.Player.TurnStarting, OnPlayerTurnStarting);
	}

	private IEnumerable<BattleAction> OnPlayerTurnStarting(UnitEventArgs args)
	{
		NotifyActivating();
		yield return new ApplyStatusEffectAction<Charging>(Owner, Value1);
	}
}
