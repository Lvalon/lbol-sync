using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;

namespace LBoL.EntityLib.StatusEffects.Basic;

[UsedImplicitly]
public sealed class NextAttackUp : StatusEffect
{
	private bool _activated;

	protected override void OnAdded(Unit unit)
	{
		_activated = false;
		HandleOwnerEvent(unit.DamageDealing, OnDamageDealing);
		ReactOwnerEvent(unit.StatisticalTotalDamageDealt, OnStatisticalTotalDamageDealt);
	}

	private void OnDamageDealing(DamageDealingEventArgs args)
	{
		if (args.DamageInfo.DamageType == DamageType.Attack && args.ActionSource is Card)
		{
			args.DamageInfo = args.DamageInfo.IncreaseBy(Level);
			args.AddModifier(this);
			if (!_activated && args.Cause != ActionCause.OnlyCalculate)
			{
				NotifyActivating();
				_activated = true;
			}
		}
	}

	private IEnumerable<BattleAction> OnStatisticalTotalDamageDealt(StatisticalDamageEventArgs args)
	{
		if (!_activated)
		{
			yield break;
		}
		foreach (KeyValuePair<Unit, IReadOnlyList<DamageEventArgs>> item in args.ArgsTable)
		{
			item.Deconstruct(out var _, out var value);
			if (value.Any((DamageEventArgs damage) => damage.ActionSource is Card card && card.CardType == CardType.Attack))
			{
				yield return new RemoveStatusEffectAction(this);
				break;
			}
		}
	}
}
