using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Battle.Interactions;
using LBoL.Core.Cards;

namespace LBoL.EntityLib.Cards.Character.Koishi;

[UsedImplicitly]
public sealed class KoishiMove : Card
{
	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		KoishiMoveAttack koishiMoveAttack = Library.CreateCard<KoishiMoveAttack>();
		KoishiMoveDefense koishiMoveDefense = Library.CreateCard<KoishiMoveDefense>();
		string inputString = "";
		string inputString2 = "";
		koishiMoveAttack.InputString = inputString;
		koishiMoveDefense.InputString = inputString2;
		List<Card> cards = new List<Card> { koishiMoveAttack, koishiMoveDefense };
		MiniSelectCardInteraction interaction = new MiniSelectCardInteraction(cards)
		{
			Source = this
		};
		yield return new InteractionAction(interaction);
		if (interaction.SelectedCard is KoishiMoveDefense)
		{
			yield return DefenseAction();
		}
		else
		{
			yield return new DrawManyCardAction(Value1);
		}
	}
}
