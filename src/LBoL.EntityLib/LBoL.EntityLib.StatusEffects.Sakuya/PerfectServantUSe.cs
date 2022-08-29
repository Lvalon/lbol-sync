using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;

namespace LBoL.EntityLib.StatusEffects.Sakuya;

[UsedImplicitly]
public sealed class PerfectServantUSe : StatusEffect
{
	[UsedImplicitly]
	public ManaGroup Mana => ManaGroup.Philosophies(1);

	protected override void OnAdded(Unit unit)
	{
		ReactOwnerEvent(Owner.TurnStarted, OnOwnerTurnStarted);
	}

	private IEnumerable<BattleAction> OnOwnerTurnStarted(UnitEventArgs args)
	{
		NotifyActivating();
		yield return new GainManaAction(Mana * Level);
		yield return new DrawManyCardAction(Level);
		yield return new RemoveStatusEffectAction(this);
	}
}
