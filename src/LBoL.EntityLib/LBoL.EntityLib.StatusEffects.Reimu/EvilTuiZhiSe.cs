using System.Collections.Generic;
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
	[UsedImplicitly]
	public int DamageRate { get; set; } = 2;

	protected override void OnAdded(Unit unit)
	{
		HandleOwnerEvent(unit.DamageDealing, OnDamageDealing);
		ReactOwnerEvent(Battle.CardUsed, OnCardUsed);
	}

	private void OnDamageDealing(DamageDealingEventArgs args)
	{
		if (args.DamageInfo.DamageType == DamageType.Attack && args.ActionSource is Card { CardType: CardType.Attack })
		{
			args.DamageInfo = args.DamageInfo.MultiplyBy(DamageRate);
			args.AddModifier(this);
		}
	}

	private IEnumerable<BattleAction> OnCardUsed(CardUsingEventArgs args)
	{
		if (args.Card.CardType == CardType.Attack)
		{
			int level = Level - 1;
			Level = level;
			if (Level <= 0)
			{
				yield return new RemoveStatusEffectAction(this);
			}
		}
	}

	public BattleAction TakeEffect()
	{
		int level = Level - 1;
		Level = level;
		if (Level <= 0)
		{
			return new RemoveStatusEffectAction(this);
		}
		return null;
	}
}
