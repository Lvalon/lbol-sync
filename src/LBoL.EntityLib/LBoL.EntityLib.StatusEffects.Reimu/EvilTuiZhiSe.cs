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

namespace LBoL.EntityLib.StatusEffects.Reimu;

[UsedImplicitly]
public sealed class EvilTuiZhiSe : StatusEffect
{
	private bool _activated;

	[UsedImplicitly]
	public int DamageRate { get; set; } = 2;

	protected override void OnAdded(Unit unit)
	{
		_activated = false;
		HandleOwnerEvent(unit.DamageDealing, OnDamageDealing);
		ReactOwnerEvent(unit.StatisticalTotalDamageDealt, OnStatisticalTotalDamageDealt);
		ReactOwnerEvent(unit.TurnEnded, OnTurnEnded);
	}

	private void OnDamageDealing(DamageDealingEventArgs args)
	{
		if (args.DamageInfo.DamageType == DamageType.Attack && args.ActionSource is Card)
		{
			args.DamageInfo = args.DamageInfo.MultiplyBy(DamageRate);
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
				int level = Level - 1;
				Level = level;
				if (Level == 0)
				{
					yield return new RemoveStatusEffectAction(this);
				}
				_activated = false;
				break;
			}
		}
	}

	private IEnumerable<BattleAction> OnTurnEnded(UnitEventArgs args)
	{
		yield return new RemoveStatusEffectAction(this);
	}
}
