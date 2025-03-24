using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;

namespace LBoL.EntityLib.StatusEffects.Neutral.TwoColor;

[UsedImplicitly]
public sealed class BailianMagicSe : StatusEffect
{
	protected override void OnAdded(Unit unit)
	{
		ReactOwnerEvent(Battle.CardUsing, OnCardUsing);
		ReactOwnerEvent(Owner.TurnStarted, OnOwnerTurnEnded);
	}

	private IEnumerable<BattleAction> OnCardUsing(CardUsingEventArgs args)
	{
		if (args.Card.CardType == CardType.Ability)
		{
			NotifyActivating();
			args.PlayTwice = true;
			args.AddModifier(this);
			int level = Level - 1;
			Level = level;
			if (Level <= 0)
			{
				yield return new RemoveStatusEffectAction(this);
			}
		}
	}

	private IEnumerable<BattleAction> OnOwnerTurnEnded(UnitEventArgs args)
	{
		yield return new RemoveStatusEffectAction(this);
	}
}
