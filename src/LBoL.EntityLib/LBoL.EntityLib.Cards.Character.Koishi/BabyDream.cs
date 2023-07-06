using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Cards;

namespace LBoL.EntityLib.Cards.Character.Koishi;

[UsedImplicitly]
public sealed class BabyDream : Card
{
	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		foreach (Card item in from c in Battle.EnumerateAllCards()
			where c.IsBasic
			select c)
		{
			item.IsEcho = true;
			item.SetTurnCost(Mana);
		}
		yield return null;
	}
}
