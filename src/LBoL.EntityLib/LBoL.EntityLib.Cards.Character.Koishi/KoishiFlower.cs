using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;
using LBoL.EntityLib.Cards.Character.Cirno;
using LBoL.EntityLib.StatusEffects.Koishi;

namespace LBoL.EntityLib.Cards.Character.Koishi;

[UsedImplicitly]
public sealed class KoishiFlower : Card
{
	public override bool Triggered
	{
		get
		{
			if (Battle != null)
			{
				return Battle.Player.HasStatusEffect<MoodEpiphany>();
			}
			return false;
		}
	}

	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		yield return DefenseAction();
		yield return AttackAction(selector);
		if (!Battle.BattleShouldEnd)
		{
			if (TriggeredAnyhow)
			{
				yield return new AddCardsToHandAction(Library.CreateCards<SummerFlower>(Value2));
			}
			else
			{
				yield return new AddCardsToHandAction(Library.CreateCards<SummerFlower>(Value1));
			}
		}
	}
}
