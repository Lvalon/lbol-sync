using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Battle.Interactions;
using LBoL.Core.Cards;

namespace LBoL.EntityLib.Cards.Character.Cirno;

[UsedImplicitly]
public sealed class CirnoConsider : Card
{
	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		List<Card> cards = new List<Card>
		{
			Library.CreateCard<CirnoConsiderDefense>(),
			Library.CreateCard<CirnoConsiderDraw>()
		};
		MiniSelectCardInteraction interaction = new MiniSelectCardInteraction(cards)
		{
			Source = this
		};
		yield return new InteractionAction(interaction);
		if (interaction.SelectedCard is CirnoConsiderDefense)
		{
			yield return DefenseAction();
		}
		else
		{
			yield return new DrawManyCardAction(Value1);
		}
	}
}
