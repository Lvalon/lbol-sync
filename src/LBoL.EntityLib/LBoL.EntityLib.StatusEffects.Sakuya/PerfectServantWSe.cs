using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Base.Extensions;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;

namespace LBoL.EntityLib.StatusEffects.Sakuya;

[UsedImplicitly]
public sealed class PerfectServantWSe : StatusEffect
{
	protected override void OnAdded(Unit unit)
	{
		ReactOwnerEvent(Owner.TurnStarted, OnOwnerTurnStarted);
	}

	private IEnumerable<BattleAction> OnOwnerTurnStarted(UnitEventArgs args)
	{
		NotifyActivating();
		if (Battle.HandZone.NotEmpty())
		{
			foreach (Card item in Battle.HandZone)
			{
				if (!(item.Cost == ManaGroup.Empty))
				{
					ManaColor[] components = item.Cost.EnumerateComponents().SampleManyOrAll(Level, GameRun.BattleRng);
					item.DecreaseTurnCost(ManaGroup.FromComponents(components));
				}
			}
		}
		yield return new RemoveStatusEffectAction(this);
	}
}
