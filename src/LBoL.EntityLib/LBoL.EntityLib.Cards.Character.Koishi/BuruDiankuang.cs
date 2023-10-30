using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;
using LBoL.EntityLib.StatusEffects.Koishi;

namespace LBoL.EntityLib.Cards.Character.Koishi;

[UsedImplicitly]
public sealed class BuruDiankuang : Card
{
	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		yield return new GainManaAction(Mana);
		yield return BuffAction<MindPassion>();
		if (!IsUpgraded)
		{
			yield break;
		}
		IEnumerable<Card> enumerable = Battle.DrawZone.Where((Card c) => c.CardType == CardType.Attack).Take(Value1);
		foreach (Card item in enumerable)
		{
			yield return new DrawSelectedCardAction(item);
		}
	}
}
