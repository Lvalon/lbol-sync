using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;

namespace LBoL.EntityLib.Exhibits.Shining;

[UsedImplicitly]
public sealed class ClassicWunvfu : ShiningExhibit
{
	protected override void OnEnterBattle()
	{
		ReactBattleEvent(Owner.TurnStarted, OnTurnStarted);
	}

	private IEnumerable<BattleAction> OnTurnStarted(UnitEventArgs args)
	{
		int num = Battle.HandZone.Count((Card card) => card.IsUpgraded);
		if (num > 0)
		{
			NotifyActivating();
			yield return new CastBlockShieldAction(Owner, Owner, new BlockInfo(num * Value1), BlockShieldType.Direct, cast: false);
		}
	}
}
