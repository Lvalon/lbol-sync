using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;
using LBoL.EntityLib.Cards.Character.Cirno.Friend;

namespace LBoL.EntityLib.Cards.Character.Cirno;

[UsedImplicitly]
public sealed class FairyWrath : Card
{
	public override bool Triggered
	{
		get
		{
			if (Battle != null)
			{
				return Battle.HandZone.Any((Card card) => card is DayaojingFriend && card.Summoned);
			}
			return false;
		}
	}

	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		yield return AttackAction(selector);
		if (!Battle.BattleShouldEnd && PlayInTriggered)
		{
			yield return new AddCardsToHandAction(Library.CreateCards<SummerFlower>(Value1, IsUpgraded));
		}
	}
}
