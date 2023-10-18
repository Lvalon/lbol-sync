using System.Collections.Generic;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;
using LBoL.EntityLib.Cards.Neutral.NoColor;

namespace LBoL.EntityLib.StatusEffects.Koishi;

public sealed class ZhuozhuangChengzhangSe : StatusEffect
{
	protected override void OnAdded(Unit unit)
	{
		ReactOwnerEvent(unit.TurnEnded, OnOwnerTurnEnded);
	}

	private IEnumerable<BattleAction> OnOwnerTurnEnded(UnitEventArgs args)
	{
		yield return new AddCardsToHandAction(Library.CreateCards<GManaCard>(Level));
		NotifyActivating();
	}
}
