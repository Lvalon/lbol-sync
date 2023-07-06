using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Base.Extensions;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Battle.Interactions;
using LBoL.Core.Cards;

namespace LBoL.EntityLib.Cards.Character.Cirno;

[UsedImplicitly]
public sealed class ColdSnap : Card
{
	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		yield return DefenseAction();
		yield return new DrawManyCardAction(Value1);
		if (!Battle.BattleShouldEnd && !Battle.HandZone.Empty())
		{
			SelectHandInteraction interaction = new SelectHandInteraction(1, 1, Battle.HandZone)
			{
				Source = this
			};
			yield return new InteractionAction(interaction);
			Card card = interaction.SelectedCards.FirstOrDefault();
			if (card != null)
			{
				yield return new MoveCardToDrawZoneAction(card, DrawZoneTarget.Bottom);
			}
		}
	}
}
