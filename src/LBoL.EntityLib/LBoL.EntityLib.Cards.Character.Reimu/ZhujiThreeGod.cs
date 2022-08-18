using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;
using LBoL.Core.StatusEffects;

namespace LBoL.EntityLib.Cards.Character.Reimu;

[UsedImplicitly]
public sealed class ZhujiThreeGod : Card
{
	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		DrawManyCardAction drawAction = new DrawManyCardAction(Value1);
		yield return drawAction;
		IReadOnlyList<Card> drawnCards = drawAction.DrawnCards;
		int num = drawnCards.Count((Card card) => card.CardType == CardType.Attack);
		int defense = drawnCards.Count((Card card) => card.CardType == CardType.Defense);
		if (num > 0)
		{
			yield return BuffAction<TempFirepower>(Value2 * num);
		}
		if (defense > 0)
		{
			yield return BuffAction<TempSpirit>(Value2 * defense);
		}
	}
}
