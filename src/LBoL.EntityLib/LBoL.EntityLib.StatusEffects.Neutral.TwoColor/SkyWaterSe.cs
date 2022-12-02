using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;

namespace LBoL.EntityLib.StatusEffects.Neutral.TwoColor;

[UsedImplicitly]
public sealed class SkyWaterSe : StatusEffect
{
	protected override void OnAdded(Unit unit)
	{
		ReactOwnerEvent(Battle.Player.TurnEnded, OnTurnEnded);
	}

	private IEnumerable<BattleAction> OnTurnEnded(UnitEventArgs args)
	{
		int num = Battle.HandZone.Count((Card c) => c.IsRetain = false);
		yield return new CastBlockShieldAction(Battle.Player, Battle.Player, num * Level, 0, BlockShieldType.Direct, cast: false);
	}
}
