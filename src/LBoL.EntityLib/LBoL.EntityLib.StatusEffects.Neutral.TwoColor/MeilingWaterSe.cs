using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;

namespace LBoL.EntityLib.StatusEffects.Neutral.TwoColor;

[UsedImplicitly]
public sealed class MeilingWaterSe : StatusEffect
{
	protected override void OnAdded(Unit unit)
	{
		ReactOwnerEvent(Battle.Player.TurnStarted, OnPlayerTurnStarted);
		Highlight = Level >= Owner.Hp;
		HandleOwnerEvent(Owner.HealingReceived, (HealEventArgs _) =>
		{
			Highlight = Level >= Owner.Hp;
		});
		HandleOwnerEvent(Owner.DamageReceived, (DamageEventArgs _) =>
		{
			Highlight = Level >= Owner.Hp;
		});
	}

	public override bool Stack(StatusEffect other)
	{
		Highlight = Level >= Owner.Hp;
		return base.Stack(other);
	}

	private IEnumerable<BattleAction> OnPlayerTurnStarted(UnitEventArgs args)
	{
		if (!Battle.BattleShouldEnd)
		{
			NotifyActivating();
			yield return new DamageAction(Owner, Owner, DamageInfo.HpLose(Level));
		}
	}
}
