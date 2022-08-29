using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Base.Extensions;
using LBoL.Core;
using LBoL.Core.Attributes;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;

namespace LBoL.EntityLib.StatusEffects.Sakuya;

[UsedImplicitly]
public sealed class PerfectServantWSe : StatusEffect
{
	[UsedImplicitly]
	public ManaGroup Anys => ManaGroup.Anys(Level);

	[LocalizeProperty(IsDecorated = true)]
	[UsedImplicitly]
	private string ExtraDescription { get; set; }

	protected override string GetBaseDescription()
	{
		if (Limit != 1)
		{
			return base.GetBaseDescription();
		}
		return ExtraDescription;
	}

	protected override void OnAdded(Unit unit)
	{
		ReactOwnerEvent(Owner.TurnStarted, OnOwnerTurnStarted);
	}

	private IEnumerable<BattleAction> OnOwnerTurnStarted(UnitEventArgs args)
	{
		NotifyActivating();
		foreach (Card item in Battle.HandZone)
		{
			if (Limit == 1)
			{
				if (item.Cost.Amount > 0)
				{
					ManaColor[] components = item.Cost.EnumerateComponents().SampleManyOrAll(Level, GameRun.BattleRng);
					item.DecreaseTurnCost(ManaGroup.FromComponents(components));
				}
			}
			else
			{
				item.DecreaseTurnCost(Anys);
			}
		}
		yield return new RemoveStatusEffectAction(this);
	}
}
