using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Battle.Interactions;
using LBoL.Core.Cards;

namespace LBoL.EntityLib.Cards.Character.Sakuya;

[UsedImplicitly]
public sealed class SakuyaFuneral : Card
{
	public override Interaction Precondition()
	{
		if (Battle.ExileZone.Count <= 0)
		{
			return null;
		}
		return new SelectCardInteraction(1, 1, Battle.ExileZone);
	}

	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		yield return SacrificeAction(Value1);
		Card card = ((SelectCardInteraction)precondition)?.SelectedCards[0];
		if (card != null)
		{
			yield return new MoveCardAction(card, CardZone.Hand);
			card.SetTurnCost(Mana);
		}
	}
}
