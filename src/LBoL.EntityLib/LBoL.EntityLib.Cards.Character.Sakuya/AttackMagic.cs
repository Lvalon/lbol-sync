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
public sealed class AttackMagic : Card
{
	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		yield return AttackAction(selector);
		if (!Battle.BattleShouldEnd)
		{
			yield return new DrawManyCardAction(Value1);
			IReadOnlyList<Card> handZone = Battle.HandZone;
			if (handZone.Count <= Value2)
			{
				yield return new DiscardManyAction(handZone);
				yield break;
			}
			SelectHandInteraction interaction = new SelectHandInteraction(Value2, Value2, handZone)
			{
				Source = this
			};
			yield return new InteractionAction(interaction);
			yield return new DiscardManyAction(interaction.SelectedCards);
		}
	}
}
