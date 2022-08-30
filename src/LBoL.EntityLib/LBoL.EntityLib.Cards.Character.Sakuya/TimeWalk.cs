using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;
using LBoL.Core.StatusEffects;

namespace LBoL.EntityLib.Cards.Character.Sakuya;

[UsedImplicitly]
public sealed class TimeWalk : Card
{
	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		yield return PerformAction.Effect(Battle.Player, "ExtraTime");
		yield return PerformAction.Sfx("ExtraTurnLaunch");
		yield return PerformAction.Animation(Battle.Player, "spell", 1.6f);
		yield return BuffAction<ExtraTurn>(1);
		List<Card> list = (from card in Battle.EnumerateAllCards()
			where card != this && card is TimeWalk
			select card).ToList();
		if (list.Count > 0)
		{
			foreach (Card item in list)
			{
				yield return new RemoveCardAction(item);
			}
		}
		yield return new RequestEndPlayerTurnAction();
	}
}
