using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;

namespace LBoL.EntityLib.StatusEffects.Enemy;

[UsedImplicitly]
public sealed class YuyukoDeath : StatusEffect
{
	public override string UnitEffectName => "YuyukoDeath";

	protected override void OnAdded(Unit unit)
	{
		ReactOwnerEvent(Owner.TurnEnding, OnOwnerTurnEnding);
		HandleOwnerEvent(Owner.HealingReceiving, OnOwnerHealing);
	}

	private IEnumerable<BattleAction> OnOwnerTurnEnding(GameEventArgs args)
	{
		if (!Battle.BattleShouldEnd)
		{
			NotifyActivating();
			yield return PerformAction.Effect(Owner, "YuyukoDeathHit");
			yield return new DamageAction(Owner, Owner, DamageInfo.HpLose(Level));
		}
	}

	private void OnOwnerHealing(HealEventArgs args)
	{
		NotifyActivating();
		args.CancelBy(this);
	}
}
