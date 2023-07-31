using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Battle.Interactions;
using LBoL.Core.Cards;
using LBoL.Core.StatusEffects;
using LBoL.EntityLib.StatusEffects.Basic;

namespace LBoL.EntityLib.Cards.Character.Sakuya;

[UsedImplicitly]
public sealed class PrivateVision : Card
{
	private Card oneTargetHand;

	public override bool DiscardCard => true;

	public override Interaction Precondition()
	{
		List<Card> list = Battle.HandZone.Where((Card hand) => hand != this).ToList();
		if (list.Count == 1)
		{
			oneTargetHand = list[0];
		}
		if (list.Count <= 1)
		{
			return null;
		}
		return new SelectHandInteraction(1, 1, list);
	}

	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		if (precondition != null)
		{
			Card card = ((SelectHandInteraction)precondition).SelectedCards[0];
			if (card != null)
			{
				yield return new DiscardAction(card);
			}
		}
		else if (oneTargetHand != null)
		{
			yield return new DiscardAction(oneTargetHand);
			oneTargetHand = null;
		}
		yield return BuffAction<Graze>(Value1);
		if (Value2 > 0)
		{
			yield return BuffAction<Reflect>(Value2);
			Reflect statusEffect = Battle.Player.GetStatusEffect<Reflect>();
			if (statusEffect != null)
			{
				statusEffect.Gun = Config.GunName;
			}
		}
	}
}
