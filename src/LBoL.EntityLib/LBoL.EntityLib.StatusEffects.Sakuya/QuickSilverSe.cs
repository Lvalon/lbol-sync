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
public sealed class QuickSilverSe : StatusEffect
{
	private bool process;

	private bool trigger;

	protected override void OnAdded(Unit unit)
	{
		NotifyChanged();
		process = false;
		trigger = false;
		ReactOwnerEvent(Battle.CardUsed, OnCardUsed);
		ReactOwnerEvent(Battle.CardUsing, OnCardUsing);
		HandleOwnerEvent(unit.DamageDealing, OnDamageDealing);
	}

	protected override void OnRemoved(Unit unit)
	{
		base.OnRemoved(unit);
		NotifyChanged();
	}

	private void OnDamageDealing(DamageDealingEventArgs args)
	{
		if (process && args.DamageInfo.DamageType == DamageType.Attack)
		{
			args.DamageInfo = args.DamageInfo.MultiplyBy(2);
			args.AddModifier(this);
			trigger = true;
		}
	}

	private IEnumerable<BattleAction> OnCardUsing(CardUsingEventArgs args)
	{
		if (args.Card.Config.Type == CardType.Attack)
		{
			process = true;
			trigger = false;
		}
		yield break;
	}

	private IEnumerable<BattleAction> OnCardUsed(CardUsingEventArgs args)
	{
		if (process && trigger)
		{
			Level--;
			if (Level == 0)
			{
				yield return new RemoveStatusEffectAction(this);
			}
			process = false;
			trigger = false;
		}
	}
}
