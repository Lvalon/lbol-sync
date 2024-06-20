using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;
using LBoL.EntityLib.StatusEffects.Cirno;

namespace LBoL.EntityLib.Cards.Character.Cirno;

[UsedImplicitly]
public sealed class ColdHearted : Card
{
	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		yield return BuffAction<ColdHeartedSe>();
		List<IceLance> list = Library.CreateCards<IceLance>(Value1).ToList();
		foreach (IceLance item in list)
		{
			item.SetTurnCost(Mana);
			item.IsEthereal = true;
			item.IsExile = true;
		}
		yield return new AddCardsToHandAction(list);
	}
}
